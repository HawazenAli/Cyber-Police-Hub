using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class ChatMessage
{
    public string MessageId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? SenderId { get; set; }

    public string? MessageText { get; set; }

    public DateTime? SentAt { get; set; }

    public int? ReadStatus { get; set; }

    public virtual Report? Report { get; set; }

    public virtual User? Sender { get; set; }
}
