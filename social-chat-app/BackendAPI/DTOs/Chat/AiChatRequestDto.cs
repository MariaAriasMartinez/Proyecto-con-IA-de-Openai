namespace BackendAPI.DTOs.Chat
{
    public class AiChatRequestDto
    {
        // Solo necesitamos el texto que escribe el usuario
        public string Message { get; set; } = string.Empty;
    }
}
