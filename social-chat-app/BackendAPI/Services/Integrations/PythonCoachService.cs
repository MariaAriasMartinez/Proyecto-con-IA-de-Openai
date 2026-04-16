using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using BackendAPI.DTOs.Chat;
using Polly;

namespace BackendAPI.Services.Integrations
{
    public class PythonCoachService : IPythonCoachService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PythonCoachService> _logger;

        private readonly IConfiguration _configuration;

        public PythonCoachService(HttpClient httpClient, ILogger<PythonCoachService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;

            // Configuramos base address
            var baseUrl = _configuration.GetSection("PythonService").GetValue<string>("BaseUrl");
            if (!string.IsNullOrEmpty(baseUrl)) _httpClient.BaseAddress = new Uri(baseUrl);

            // 🟢 FORZAMOS LA PACIENCIA A 5 MINUTOS Y IGNORAMOS EL APPSETTINGS
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        public async Task<string> CallLLMAsync(PythonChatRequestDto request)
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(request, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Resilience: retry + circuit-breaker using Polly policies
                var retryPolicy = Policy<HttpResponseMessage>
                    .Handle<HttpRequestException>()
                    .OrResult(msg => (int)msg.StatusCode >= 500)
                    .WaitAndRetryAsync(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4) },
                        onRetry: (outcome, timespan, retryAttempt, context) =>
                        {
                            _logger.LogWarning("CallLLMAsync retry {RetryAttempt} after {Delay} due to {Reason}", retryAttempt, timespan, outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString());
                        });

                var circuitBreaker = Policy<HttpResponseMessage>
                    .Handle<HttpRequestException>()
                    .OrResult(msg => (int)msg.StatusCode >= 500)
                    .CircuitBreakerAsync(2, TimeSpan.FromSeconds(30),
                        onBreak: (outcome, ts) => _logger.LogWarning("Circuit broken for {Duration} due to {Reason}", ts, outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()),
                        onReset: () => _logger.LogInformation("Circuit reset."));

                var policyWrap = Policy.WrapAsync(retryPolicy, circuitBreaker);

                // Use configured endpoint (default configured in appsettings: PythonService:ChatEndpoint)
                var endpoint = _configuration.GetSection("PythonService").GetValue<string>("ChatEndpoint") ?? "api/chat";
                var response = await policyWrap.ExecuteAsync(() => _httpClient.PostAsync(endpoint, content));

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("CallLLMAsync: IA returned {StatusCode}", response.StatusCode);
                    return "La IA no está disponible en este momento.";
                }

                var responseString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(responseString);

                if (doc.RootElement.TryGetProperty("response", out var resp))
                {
                    return resp.GetString() ?? string.Empty;
                }

                return responseString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling LLM endpoint.");
                return "Error de conexión con la IA.";
            }
        }

        // Note: GetAdviceFromAiAsync removed in favor of CallLLMAsync(PythonChatRequestDto)
    }
}
