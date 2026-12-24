using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class ChatScreenshot
{
    public string ScreenshotId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? FilePath { get; set; }

    public string? ExtractedText { get; set; }

    public virtual Report? Report { get; set; }
}
