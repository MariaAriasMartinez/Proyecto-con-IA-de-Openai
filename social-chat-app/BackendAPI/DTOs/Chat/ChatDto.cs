namespace BackendAPI.DTOs.Chat
{
    public class ChatDto
    {
        public int UserId { get; set; }
        public required string Message { get; set; }
        public required string Response { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
