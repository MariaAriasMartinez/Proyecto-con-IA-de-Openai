using BackendAPI.DTOs.Chat;
using BackendAPI.Entities;

namespace BackendAPI.Services.Chat
{
    public interface IChatService
    {
        Task<ChatResponseDto> SendMessageAsync(ChatRequestDto request);
        Task<IEnumerable<ChatHistory>> GetChatHistoryAsync(int userId);
    }
}
