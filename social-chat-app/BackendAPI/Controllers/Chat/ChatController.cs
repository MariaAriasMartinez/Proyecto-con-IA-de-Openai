using BackendAPI.DTOs.Chat;
using BackendAPI.Services.Chat;
using BackendAPI.Services.Integrations;
using BackendAPI.Data;
using BackendAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace BackendAPI.Controllers.Chat
{
    [Route("api/chat")]
    [ApiController]
    [Authorize] // <--- IMPORTANTE: El controlador debe estar protegido
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly ApplicationDbContext _context;
        private readonly IPythonCoachService _aiService;

        public ChatController(IChatService chatService, ApplicationDbContext context, IPythonCoachService aiService)
        {
            _chatService = chatService;
            _context = context;
            _aiService = aiService;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequestDto chatDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            // Aseguramos que el DTO contiene el id del usuario autenticado
            chatDto.UserId = userId;

            var response = await _chatService.SendMessageAsync(chatDto);
            return Ok(response);
        }

        // Método integrado: enviar con historial y llamada directa al LLM
        [HttpPost("enviar")]
        public async Task<IActionResult> Enviar([FromBody] ChatRequestDto request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            // 1. Recuperamos el historial del usuario
            var historial = await _context.ChatHistories
                .Where(ch => ch.UserId == userId)
                .OrderByDescending(ch => ch.CreatedAt)
                .Take(10) // Tomamos las últimas 10 entradas -> hasta 20 mensajes
                .ToListAsync();

            // Revertimos para tener orden cronológico
            historial.Reverse();

            // 2. Construimos la estructura tipada que espera el microservicio Python
            var historyForPython = new List<ChatHistoryMessageDto>();
            historyForPython.Add(new ChatHistoryMessageDto { Role = "system", Content = "Eres un Fit AI Coach motivador." });

            int accumulated = 0;
            const int MaxTotalChars = 3000;

            foreach (var h in historial)
            {
                var userText = h.Message ?? string.Empty;
                var assistantText = h.Response ?? string.Empty;

                var pairSize = userText.Length + assistantText.Length;
                if (accumulated + pairSize > MaxTotalChars)
                {
                    if (accumulated + userText.Length <= MaxTotalChars && !string.IsNullOrWhiteSpace(userText))
                    {
                        historyForPython.Add(new ChatHistoryMessageDto { Role = "user", Content = userText });
                        accumulated += userText.Length;
                    }
                    break;
                }

                if (!string.IsNullOrWhiteSpace(userText))
                {
                    historyForPython.Add(new ChatHistoryMessageDto { Role = "user", Content = userText });
                    accumulated += userText.Length;
                }

                if (!string.IsNullOrWhiteSpace(assistantText))
                {
                    historyForPython.Add(new ChatHistoryMessageDto { Role = "assistant", Content = assistantText });
                    accumulated += assistantText.Length;
                }
            }

            // Añadimos el nuevo mensaje del usuario como prompt
            var payload = new PythonChatRequestDto
            {
                Prompt = request.Message,
                History = historyForPython
            };

            // 3. Llamamos al LLM pasando la petición tipada
            var respuestaIA = await _aiService.CallLLMAsync(payload);

            // 4. Guardamos en la BD
            var chatRecord = new ChatHistory
            {
                UserId = userId,
                Message = request.Message,
                Response = respuestaIA,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatHistories.Add(chatRecord);
            await _context.SaveChangesAsync();

            return Ok(new { response = respuestaIA });
        }

        // 👇 NUEVO ENDPOINT PARA RECUPERAR EL HISTORIAL 👇
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var history = await _chatService.GetChatHistoryAsync(userId);

            // Le damos la vuelta para que en la app salga ordenado de más viejo a más nuevo
            return Ok(history.Reverse());
        }
    }
}