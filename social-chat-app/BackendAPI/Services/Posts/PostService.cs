using System;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BackendAPI.Data;
using BackendAPI.DTOs.Posts;
using BackendAPI.DTOs.Chat;
using BackendAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace BackendAPI.Services.Posts
{
    public class PostService : IPostService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<PostService> _logger;

        public PostService(ApplicationDbContext context, IHttpClientFactory httpClientFactory, ILogger<PostService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
        {
            return await _context.Posts
                .Include(p => p.User) 
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Content = p.Content,
                    UserId = p.UserId,
                    UserName = p.User.UserName ?? "Usuario Desconocido",
                    AuthorProfilePictureUrl = p.User.ProfilePictureUrl, 
                    CreatedAt = p.CreatedAt,
                    ImageUrl = p.ImageUrl,
                    AiFeedback = p.AiFeedback,
                    Points = p.Points
                }).ToListAsync();
        }

        public async Task<PostDto?> GetPostByIdAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.User) 
                .Where(p => p.Id == id)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Content = p.Content,
                    UserId = p.UserId,
                    UserName = p.User.UserName ?? "Usuario Desconocido",
                    AuthorProfilePictureUrl = p.User.ProfilePictureUrl, 
                    CreatedAt = p.CreatedAt,
                    ImageUrl = p.ImageUrl,
                    AiFeedback = p.AiFeedback,
                    Points = p.Points
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PostDto> CreatePostAsync(CreatePostDto createPostDto, int userId, string? imageUrl)
        {
            var user = await _context.Users.FindAsync(userId);

            var post = new Post
            {
                UserId = userId,
                Content = createPostDto.Content,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow,
                Points = 5,
                IsValidated = false,
                AiFeedback = "Procesando información..."
            };

            // --- 🤖 LÓGICA IA (PYTHON) ---
            try
            {
                // Creamos un cliente "limpio", sin la base address del chat
                var client = _httpClientFactory.CreateClient();
                var aiRequest = new { content = post.Content };

                // 🟢 Le damos la dirección ABSOLUTA de la IA de HuggingFace (Puerto 8000)
                var response = await client.PostAsJsonAsync("http://127.0.0.1:8000/analyze-post", aiRequest);

                if (response.IsSuccessStatusCode)
                {
                    var aiData = await response.Content.ReadFromJsonAsync<AiResponseDto>();
                    if (aiData != null)
                    {
                        post.AiFeedback = aiData.ai_feedback;
                        post.Points = aiData.points;
                        post.IsValidated = true;
                    }
                }
                else
                {
                    post.AiFeedback = "La IA está descansando. ¡Suma 5 puntos de cortesía! 💪";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error de conexión con el servicio de IA al procesar el post.");
                post.AiFeedback = "IA fuera de línea temporalmente. ¡Puntos base añadidos! ✨";
                post.Points = 5;
            }

            _context.Posts.Add(post);

            if (user != null)
            {
                user.TotalExperience += post.Points;
                user.Rank = CalcularRango(user.TotalExperience);
                user.PostCount += 1; 

                _context.Users.Update(user);
            }

            await _context.SaveChangesAsync();

            return new PostDto
            {
                Id = post.Id,
                Content = post.Content,
                UserId = post.UserId,
                UserName = user?.UserName ?? "Usuario Desconocido",
                AuthorProfilePictureUrl = user?.ProfilePictureUrl, 
                CreatedAt = post.CreatedAt,
                ImageUrl = post.ImageUrl,
                AiFeedback = post.AiFeedback,
                Points = post.Points
            };
        }

        public async Task<bool> DeletePostAsync(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return false;

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(int TotalPoints, string Rank)> GetUserStatsAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return (0, "Desconocido");

            if (user.TotalExperience == 0)
            {
                int puntosHistoricos = await _context.Posts
                    .Where(p => p.UserId == userId)
                    .SumAsync(p => p.Points);

                if (puntosHistoricos > 0)
                {
                    user.TotalExperience = puntosHistoricos;
                    user.Rank = CalcularRango(puntosHistoricos);
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                }
            }

            return (user.TotalExperience, user.Rank ?? "🥉 Principiante");
        }

        private string CalcularRango(int experiencia)
        {
            return experiencia switch
            {
                <= 50 => "🥉 Principiante",
                <= 150 => "🥈 Atleta",
                <= 300 => "🥇 Bestia",
                _ => "🏆 Leyenda Fitness"
            };
        }
    }
}
