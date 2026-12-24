using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class Investigator
{
    public string InvestigatorId { get; set; } = null!;

    public string? UserId { get; set; }

    public string? BadgeNumber { get; set; }

    public string? Department { get; set; }

    public int? CasesSolved { get; set; }

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual User? User { get; set; }
}
