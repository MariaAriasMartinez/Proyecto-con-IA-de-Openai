namespace BackendAPI.DTOs.Chat
{
    public class ChatRequestDto
    {
        public int UserId { get; set; }
        public required string Message { get; set; } = string.Empty;
    }
}
