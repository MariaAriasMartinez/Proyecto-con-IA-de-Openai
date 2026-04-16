namespace BackendAPI.DTOs.Chat
{
    public class ChatResponseDto
    {
        public required string Response { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
