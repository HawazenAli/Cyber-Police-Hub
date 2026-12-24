using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class Notification
{
    public string NotificationId { get; set; } = null!;

    public string ReportId { get; set; } = null!;

    public string RecipientUserId { get; set; } = null!;

    public string? SenderUserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Body { get; set; }

    public DateTime? ReadAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User RecipientUser { get; set; } = null!;

    public virtual Report Report { get; set; } = null!;

    public virtual User? SenderUser { get; set; }
}
