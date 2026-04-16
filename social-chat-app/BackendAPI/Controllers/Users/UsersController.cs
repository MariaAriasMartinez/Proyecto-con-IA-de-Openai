using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using BackendAPI.Entities;
using BackendAPI.DTOs.Users;
using System.Security.Claims;
using System.Threading.Tasks;
using System.IO;
using System;

namespace BackendAPI.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<User> _userManager;

        public UsersController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null) return Unauthorized();

            var user = await _userManager.FindByIdAsync(userIdStr);
            if (user == null) return NotFound("Usuario no encontrado");

            var profile = new UserProfileDto
            {
                UserName = user.UserName ?? "Usuario",
                Email = user.Email ?? "",
                Bio = user.Bio,
                ProfilePictureUrl = user.ProfilePictureUrl,
                PostCount = user.PostCount,
                TotalExperience = user.TotalExperience,
                Rank = user.Rank ?? "🥉 Principiante",
                CreatedAt = user.CreatedAt
            };

            return Ok(profile);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null) return Unauthorized();

            var user = await _userManager.FindByIdAsync(userIdStr);
            if (user == null) return NotFound("Usuario no encontrado");

            // 🟢 1. Lógica para cambiar el UserName
            if (!string.IsNullOrEmpty(dto.UserName) && dto.UserName != user.UserName)
            {
                // Verificar si el nombre ya existe
                var existingUser = await _userManager.FindByNameAsync(dto.UserName);
                if (existingUser != null)
                {
                    return BadRequest("El nombre de usuario ya está en uso.");
                }

                // Cambiar el UserName (Identity se encarga de normalizarlo)
                var setUserNameResult = await _userManager.SetUserNameAsync(user, dto.UserName);
                if (!setUserNameResult.Succeeded)
                {
                    return BadRequest("Error al actualizar el nombre de usuario.");
                }
            }

            // 2. Actualizamos la Bio
            user.Bio = dto.Bio;

            // 3. Lógica para la Foto
            if (dto.ProfilePicture != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.ProfilePicture.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ProfilePicture.CopyToAsync(stream);
                }

                user.ProfilePictureUrl = "/uploads/profiles/" + uniqueFileName;
            }
            else if (!string.IsNullOrEmpty(dto.ProfilePictureUrl))
            {
                user.ProfilePictureUrl = dto.ProfilePictureUrl;
            }

            // 4. Guardamos los cambios finales (Bio y Foto)
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return Ok(new
                {
                    message = "¡Perfil actualizado con éxito!",
                    userName = user.UserName, // 🟢 Devolvemos el nuevo nombre
                    profilePictureUrl = user.ProfilePictureUrl
                });
            }

            return BadRequest("Error al actualizar los datos del perfil.");
        }
    }
}
