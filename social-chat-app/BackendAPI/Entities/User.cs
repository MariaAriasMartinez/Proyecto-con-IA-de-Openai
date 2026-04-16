using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace BackendAPI.Entities
{
    // Heredamos de IdentityUser<int> para tener Id, UserName, Email, etc. automáticamente
    public class User : IdentityUser<int>
    {
        // --- CAMPOS BASE DE GAMIFICACIÓN ---
        public DateTime CreatedAt { get; set; }
        public int TotalExperience { get; set; }
        public string? Rank { get; set; }

        // 🟢 NUEVOS CAMPOS (Personalización del Perfil) ---
        public int PostCount { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }

        // --- RELACIONES ---
        public ICollection<Post> Posts { get; set; }

        public User()
        {
            CreatedAt = DateTime.UtcNow;
            TotalExperience = 0;
            PostCount = 0; // Aseguramos que empiece en 0
            Posts = new List<Post>();
        }
    }
}