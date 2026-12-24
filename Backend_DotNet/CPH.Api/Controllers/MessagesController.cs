using Microsoft.AspNetCore.Mvc;
using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("{reportId}")]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetMessages(string reportId)
        {
            var messages = await _messageService.GetMessagesByReportIdAsync(reportId);
            return Ok(messages);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto request)
        {
            var msg = await _messageService.SendMessageAsync(
                request.ReportId,
                request.SenderId,
                request.MessageText);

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
