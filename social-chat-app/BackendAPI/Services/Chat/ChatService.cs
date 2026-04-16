using BackendAPI.Data;
using BackendAPI.DTOs.Chat;
using BackendAPI.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackendAPI.Services.Integrations;

namespace BackendAPI.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPythonCoachService _aiCoachService;

        public ChatService(ApplicationDbContext context, IPythonCoachService aiCoachService)
        {
            _context = context;
            _aiCoachService = aiCoachService;
        }

        public async Task<ChatResponseDto> SendMessageAsync(ChatRequestDto request)
        {
            const int MaxHistoryEntries = 50;
            const int MaxTotalChars = 3000;

            // 1. Obtenemos los más recientes primero (orden descendente por fecha)
            var recent = await _context.ChatHistories
                .Where(ch => ch.UserId == request.UserId)
                .OrderByDescending(ch => ch.CreatedAt)
                .Take(MaxHistoryEntries)
                .ToListAsync();

            var historyForPython = new List<ChatHistoryMessageDto>();
            int accumulated = 0;

            // 2. Recorremos de MÁS NUEVO a MÁS VIEJO
            foreach (var h in recent)
            {
                var userText = h.Message ?? string.Empty;
                var assistantText = h.Response ?? string.Empty;

                var pairSize = userText.Length + assistantText.Length;

                // Si al añadir este par superamos el límite, cortamos.
                // Como leemos desde los nuevos, los que se quedan fuera son los más antiguos.
                if (accumulated + pairSize > MaxTotalChars)
                {
                    break;
                }

                // 3. Insertamos en la posición 0. 
                // Ojo al orden de inserción en el mismo turno: primero insertamos el assistant, 
                // luego el user. Así, al empujarlos hacia atrás, quedan en orden natural (User -> Assistant).
                if (!string.IsNullOrWhiteSpace(assistantText))
                {
                    historyForPython.Insert(0, new ChatHistoryMessageDto { Role = "assistant", Content = assistantText });
                    accumulated += assistantText.Length;
                }

                if (!string.IsNullOrWhiteSpace(userText))
                {
                    historyForPython.Insert(0, new ChatHistoryMessageDto { Role = "user", Content = userText });
                    accumulated += userText.Length;
                }
            }

            // 4. Una vez tenemos el historial listo, metemos el prompt de sistema en la posición 0 (el principio de todo)
            historyForPython.Insert(0, new ChatHistoryMessageDto { Role = "system", Content = "Eres un Fit AI Coach motivador." });

            var payload = new PythonChatRequestDto
            {
                Prompt = request.Message,
                History = historyForPython
            };

            var respuesta = await _aiCoachService.CallLLMAsync(payload);

            var chatHistory = new ChatHistory
            {
                UserId = request.UserId,
                Message = request.Message,
                Response = respuesta,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatHistories.Add(chatHistory);
            await _context.SaveChangesAsync();

            return new ChatResponseDto
            {
                Response = respuesta,
                CreatedAt = chatHistory.CreatedAt
            };
        }

        public async Task<IEnumerable<ChatHistory>> GetChatHistoryAsync(int userId)
        {
            return await _context.ChatHistories
                .Where(ch => ch.UserId == userId)
                .OrderByDescending(ch => ch.CreatedAt)
                .ToListAsync();
        }
    }
}