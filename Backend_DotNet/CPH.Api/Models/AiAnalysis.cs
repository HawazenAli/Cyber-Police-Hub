using System;
using System.Collections.Generic;

namespace CPH.Api.Models;

public partial class AiAnalysis
{
    public string AnalysisId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? AnalysisType { get; set; }

    public string? Result { get; set; }

    public double? ConfidenceScore { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Report? Report { get; set; }
}
