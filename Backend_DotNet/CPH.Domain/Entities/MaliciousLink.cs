using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class MaliciousLink
{
    public string LinkId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? LinkUrl { get; set; }

    public string? ServerCountry { get; set; }

    public string? ThreatLevel { get; set; }

    public int? IsBlacklisted { get; set; }

    public int? VpnDetected { get; set; }

    public virtual Report? Report { get; set; }
}
