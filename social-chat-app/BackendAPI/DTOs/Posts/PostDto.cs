namespace BackendAPI.DTOs.Posts
{
    public class PostDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? AuthorProfilePictureUrl { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ImageUrl { get; set; }
        public string? AiFeedback { get; set; }
        public int Points { get; set; }
    }
}
