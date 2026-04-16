using BackendAPI.Data;
using BackendAPI.Entities;
using BackendAPI.Services.Auth;
using BackendAPI.Services.Posts;
using BackendAPI.Services.Chat;
using BackendAPI.Services.Integrations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        // Configuración de la Base de Datos (SQL Server)
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

        // Identity
        services.AddIdentity<User, IdentityRole<int>>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // JWT Authentication
        var jwtSection = Configuration.GetSection("Jwt");
        // Prefer environment variables for secrets in development/CI
        var key = Environment.GetEnvironmentVariable("JWT_KEY") ?? jwtSection.GetValue<string>("Key") ?? "ClaveSuperSecretaPorDefectoParaQueNoFalle123!";
        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? jwtSection.GetValue<string>("Issuer");
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? jwtSection.GetValue<string>("Audience");
        var duration = int.TryParse(Environment.GetEnvironmentVariable("JWT_DURATION"), out var d) ? d : jwtSection.GetValue<int>("DurationInMinutes");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
        })
        .AddJwtBearer("Bearer", options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
            };
        });

        services.AddControllers();

        // Generador de Swagger
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Pega tu token JWT aquí abajo (sin la palabra Bearer, el sistema la pone por ti)."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

        // Registro de Servicios para la lógica de negocio
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IChatService, ChatService>();

        // 👇 AÑADIDO: Habilita a tu backend C# para hacer llamadas HTTP a otros microservicios (como el de Python)

        // 🟢 1. Registramos HttpClient para IPythonCoachService con 5 minutos de Timeout
        services.AddHttpClient<IPythonCoachService, PythonCoachService>(client =>
        {
            // BaseAddress and timeout are configured inside the service using IConfiguration
            // Le damos 5 minutos completos de paciencia para que la IA genere su respuesta
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        // 🟢 2. Named client to be used by other services (e.g., PostService) 
        services.AddHttpClient("PythonService", client =>
        {
            var baseUrl = Configuration.GetSection("PythonService").GetValue<string>("BaseUrl");
            if (!string.IsNullOrEmpty(baseUrl)) client.BaseAddress = new Uri(baseUrl);

            // También le asignamos 5 minutos por defecto, o lo que diga el appsettings.json si está configurado en minutos
            client.Timeout = TimeSpan.FromMinutes(Configuration.GetSection("PythonService").GetValue<int?>("TimeoutMinutes") ?? 5);
        });

        // Configuración de CORS específica para el entorno de desarrollo
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAngular",
                builder => builder.WithOrigins("http://localhost:4200") // Puerto de Angular
                                  .AllowAnyMethod()
                                  .AllowAnyHeader());
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "BackendAPI v1"));
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        app.UseRouting();

        app.UseCors("AllowAngular");

        app.UseAuthentication();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}