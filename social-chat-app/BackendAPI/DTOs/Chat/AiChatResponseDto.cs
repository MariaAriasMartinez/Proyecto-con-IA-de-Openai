namespace BackendAPI.DTOs.Chat
{
    public class AiChatResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public string Sender { get; set; } = "bot"; // Para que Angular sepa pintarlo de otro color
    }
}
