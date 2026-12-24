using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Services;

public class MessageService : IMessageService
{
    private readonly IGenericRepository<ChatMessage> _messageRepository;

    public MessageService(IGenericRepository<ChatMessage> messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task<IEnumerable<ChatMessage>> GetMessagesByReportIdAsync(string reportId)
    {
        var messages = await _messageRepository.FindAsync(m => m.ReportId == reportId);
        return messages.OrderBy(m => m.SentAt);
    }

    public async Task<ChatMessage> SendMessageAsync(string reportId, string? senderId, string messageText)
    {
        var msg = new ChatMessage
        {
            MessageId = Guid.NewGuid().ToString(),
            ReportId = reportId,
            SenderId = senderId,
            MessageText = messageText,
            ReadStatus = 0,
            SentAt = DateTime.UtcNow
        };

        await _messageRepository.AddAsync(msg);
        await _messageRepository.SaveChangesAsync();
        return msg;
    }
}
