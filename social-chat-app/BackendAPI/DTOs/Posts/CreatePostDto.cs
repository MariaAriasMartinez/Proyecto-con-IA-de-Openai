using Microsoft.AspNetCore.Http; // Necesario para IFormFile

namespace BackendAPI.DTOs.Posts
{
    public class CreatePostDto
    {
        public required string Content { get; set; }

        // Esta es la foto que nos enviará Angular (opcional)
        public IFormFile? Image { get; set; }
    }
}
