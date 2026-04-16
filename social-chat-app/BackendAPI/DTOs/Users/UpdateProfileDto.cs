using Microsoft.AspNetCore.Http;

namespace BackendAPI.DTOs.Users
{
    public class UpdateProfileDto
    {
        public string? UserName { get; set; } 
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
