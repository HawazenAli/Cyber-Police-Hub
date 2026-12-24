using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class ReverseImageSearch
{
    public string ReverseId { get; set; } = null!;

    public string? MediaId { get; set; }

    public string? PotentialMatches { get; set; }

    public double? MatchScore { get; set; }

    public virtual MediaFile? Media { get; set; }
}
