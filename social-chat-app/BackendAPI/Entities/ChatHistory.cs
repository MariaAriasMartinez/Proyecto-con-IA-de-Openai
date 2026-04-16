using System;

namespace BackendAPI.Entities
{
    public class ChatHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public required string Message { get; set; } = string.Empty;
        public required string Response { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; } = null!;
    }
}