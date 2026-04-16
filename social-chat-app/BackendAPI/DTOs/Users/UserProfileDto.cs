namespace BackendAPI.DTOs.Users
{
    // 📨 Este DTO es lo que le enviamos a Angular para que pinte el perfil
    public class UserProfileDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public int PostCount { get; set; }
        public int TotalExperience { get; set; }
        public string? Rank { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
