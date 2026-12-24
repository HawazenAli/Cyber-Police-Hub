using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class AuditLog
{
    public int LogId { get; set; }

    public string? UserId { get; set; }

    public string? ActionType { get; set; }

    public string? IpAddress { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
