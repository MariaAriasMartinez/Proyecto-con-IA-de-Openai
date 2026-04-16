using System.Collections.Generic;

namespace BackendAPI.DTOs.Chat
{
    public class ChatHistoryMessageDto
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class PythonChatRequestDto
    {
        public string Prompt { get; set; } = string.Empty;
        public List<ChatHistoryMessageDto> History { get; set; } = new List<ChatHistoryMessageDto>();
    }
}
