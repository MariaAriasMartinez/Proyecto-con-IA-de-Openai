namespace BackendAPI.DTOs.Auth
{
    public class LoginResponseDto
    {
        public required bool Success { get; set; }
        public required string Token { get; set; } = string.Empty;
        public string? Message { get; set; } // Opcional, solo si hay error o info extra
    }
}
