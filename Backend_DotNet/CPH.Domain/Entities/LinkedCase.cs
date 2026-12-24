using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class LinkedCase
{
    public string LinkCaseId { get; set; } = null!;

    public string? ReportId1 { get; set; }

    public string? ReportId2 { get; set; }

    public int? SameStyle { get; set; }

    public string? LinkReason { get; set; }

    public virtual Report? ReportId1Navigation { get; set; }

    public virtual Report? ReportId2Navigation { get; set; }
}
