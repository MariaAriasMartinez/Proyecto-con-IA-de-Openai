using System.Text.Json.Serialization;

namespace BackendAPI.DTOs.Chat
{
    public class AiResponseDto
    {
        // Usamos esta etiqueta para asegurar que lee bien el JSON de Python
        [JsonPropertyName("ai_feedback")]
        public string? ai_feedback { get; set; }

        [JsonPropertyName("points")]
        public int points { get; set; }
    }
}
