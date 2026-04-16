using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Claims; // Importante para ClaimTypes
using BackendAPI.DTOs.Posts;
using BackendAPI.Services.Posts;
using Microsoft.AspNetCore.Authorization;

namespace BackendAPI.Controllers.Posts
{
    [Route("api/posts")]
    [ApiController]
    [Authorize]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetPosts()
        {
            var posts = await _postService.GetAllPostsAsync();
            return Ok(posts);
        }

        [HttpPost]
        public async Task<ActionResult<PostDto>> CreatePost([FromForm] CreatePostDto createPostDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim);
            string? imageUrl = null;

            // Si el usuario adjuntó una imagen, la guardamos en el servidor
            if (createPostDto.Image != null)
            {
                // Creamos una carpeta "uploads" dentro de "wwwroot" si no existe
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generamos un nombre único para la imagen para que no se sobreescriban
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + createPostDto.Image.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Guardamos el archivo físicamente
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await createPostDto.Image.CopyToAsync(fileStream);
                }

                // Esta es la ruta relativa que guardaremos en la base de datos
                imageUrl = "/uploads/" + uniqueFileName;
            }

            // Le pasamos todo al servicio
            var createdPost = await _postService.CreatePostAsync(createPostDto, userId, imageUrl);

            return CreatedAtAction(nameof(GetPost), new { id = createdPost.Id }, createdPost);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PostDto>> GetPost(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null) return NotFound();

            return Ok(post);
        }

        // 🗑️ RUTA PARA BORRAR
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var result = await _postService.DeletePostAsync(id);

            if (!result)
            {
                return NotFound(new { message = "Publicación no encontrada" });
            }

            return Ok(new { message = "Publicación borrada con éxito" });
        }

        [HttpGet("my-stats")]
        [Authorize]
        public async Task<IActionResult> GetMyStats()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);
            var stats = await _postService.GetUserStatsAsync(userId);

            return Ok(new { totalPoints = stats.TotalPoints, rank = stats.Rank });
        }
    }
}
