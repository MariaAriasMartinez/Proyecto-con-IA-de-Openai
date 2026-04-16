using System;

namespace BackendAPI.Entities
{
    public class Post
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public required string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }        // Opcional
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? AiFeedback { get; set; }      // Opcional (llega después)
        public int Points { get; set; }
        public bool IsValidated { get; set; }

        public virtual User User { get; set; } = null!;
    }
}