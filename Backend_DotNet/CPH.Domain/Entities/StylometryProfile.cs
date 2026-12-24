using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class StylometryProfile
{
    public string StyleId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? RepeatedWords { get; set; }

    public string? SpellingErrors { get; set; }

    public string? SuspectedDialect { get; set; }

    public string? KeyPhrases { get; set; }

    public virtual Report? Report { get; set; }
}
