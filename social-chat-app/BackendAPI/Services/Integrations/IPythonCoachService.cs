using BackendAPI.DTOs.Chat;
using System.Collections.Generic;

namespace BackendAPI.Services.Integrations
{
    public interface IPythonCoachService
    {
        Task<string> CallLLMAsync(PythonChatRequestDto request);
    }
}
