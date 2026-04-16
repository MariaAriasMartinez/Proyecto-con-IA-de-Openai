using System.Collections.Generic;
using System.Threading.Tasks;
using BackendAPI.DTOs.Posts;

namespace BackendAPI.Services.Posts
{
    public interface IPostService
    {
        Task<IEnumerable<PostDto>> GetAllPostsAsync();

        Task<PostDto?> GetPostByIdAsync(int id);

        Task<PostDto> CreatePostAsync(CreatePostDto createPostDto, int userId, string? imageUrl);

        Task<bool> DeletePostAsync(int id);

        Task<(int TotalPoints, string Rank)> GetUserStatsAsync(int userId);
    }
}
