using CPH.Domain.Entities;

namespace CPH.Domain.Interfaces;

public interface IMessageService
{
    Task<IEnumerable<ChatMessage>> GetMessagesByReportIdAsync(string reportId);
    Task<ChatMessage> SendMessageAsync(string reportId, string? senderId, string messageText);
}
