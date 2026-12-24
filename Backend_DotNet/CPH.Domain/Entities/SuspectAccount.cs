using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class SuspectAccount
{
    public string AccountId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? PlatformName { get; set; }

    public string? Username { get; set; }

    public int? FollowersCount { get; set; }

    public int? FollowingCount { get; set; }

    public int? IsBot { get; set; }

    public string? CreatedAt { get; set; }

    public string? UsernameChanges { get; set; }

    public string? AccountClassification { get; set; }

    public virtual Report? Report { get; set; }
}
