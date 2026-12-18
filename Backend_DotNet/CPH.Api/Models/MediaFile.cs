using System;
using System.Collections.Generic;

namespace CPH.Api.Models;

public partial class MediaFile
{
    public string MediaId { get; set; } = null!;

    public string? ReportId { get; set; }

    public string? FileType { get; set; }

    public string? FilePath { get; set; }

    public string? ExifData { get; set; }

    public double? DeepfakeScore { get; set; }

    public virtual Report? Report { get; set; }

    public virtual ICollection<ReverseImageSearch> ReverseImageSearches { get; set; } = new List<ReverseImageSearch>();
}
