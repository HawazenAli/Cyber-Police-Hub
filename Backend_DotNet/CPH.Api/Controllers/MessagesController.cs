using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CPH.Api.Models;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly CphDbContext _context;

        public MessagesController(CphDbContext context)
        {
            _context = context;
        }

        // جلب رسائل بلاغ محدد
        [HttpGet("{reportId}")]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetMessages(string reportId)
        {
            return await _context.ChatMessages
                .Where(m => m.ReportId == reportId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        // إرسال رسالة جديدة
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto request)
        {
            var msg = new ChatMessage
            {
                MessageId = Guid.NewGuid().ToString(),
                ReportId = request.ReportId,
                SenderId = request.SenderId,
                MessageText = request.MessageText,
                ReadStatus = 0,
                SentAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            return Ok(msg);
        }
    }

    public class SendMessageDto
    {
        public string ReportId { get; set; } = null!;
        public string? SenderId { get; set; }
        public string MessageText { get; set; } = null!;
    }
}