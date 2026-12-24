using System;
using System.Collections.Generic;

namespace CPH.Domain.Entities;

public partial class Report
{
    public string ReportId { get; set; } = null!;

    public string? UserId { get; set; }

    public string? InvestigatorId { get; set; }

    public string? ReportType { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public double? FinancialAmount { get; set; }

    public string? ResidencyInfo { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public string? Notes { get; set; }

    public string? CaseStage { get; set; }

    public virtual ICollection<AiAnalysis> AiAnalyses { get; set; } = new List<AiAnalysis>();

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual ICollection<ChatScreenshot> ChatScreenshots { get; set; } = new List<ChatScreenshot>();

    public virtual Investigator? Investigator { get; set; }

    public virtual ICollection<LinkedCase> LinkedCaseReportId1Navigations { get; set; } = new List<LinkedCase>();

    public virtual ICollection<LinkedCase> LinkedCaseReportId2Navigations { get; set; } = new List<LinkedCase>();

    public virtual ICollection<MaliciousLink> MaliciousLinks { get; set; } = new List<MaliciousLink>();

    public virtual ICollection<MediaFile> MediaFiles { get; set; } = new List<MediaFile>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<StylometryProfile> StylometryProfiles { get; set; } = new List<StylometryProfile>();

    public virtual ICollection<SuspectAccount> SuspectAccounts { get; set; } = new List<SuspectAccount>();

    public virtual User? User { get; set; }
}
