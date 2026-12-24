using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

using CPH.Domain.Entities;
namespace CPH.Data;

public partial class CphDbContext : DbContext
{
    public CphDbContext()
    {
    }

    public CphDbContext(DbContextOptions<CphDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AiAnalysis> AiAnalyses { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<ChatScreenshot> ChatScreenshots { get; set; }

    public virtual DbSet<Investigator> Investigators { get; set; }

    public virtual DbSet<LinkedCase> LinkedCases { get; set; }

    public virtual DbSet<MaliciousLink> MaliciousLinks { get; set; }

    public virtual DbSet<MediaFile> MediaFiles { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<ReverseImageSearch> ReverseImageSearches { get; set; }

    public virtual DbSet<StylometryProfile> StylometryProfiles { get; set; }

    public virtual DbSet<SuspectAccount> SuspectAccounts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=cph.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiAnalysis>(entity =>
        {
            entity.HasKey(e => e.AnalysisId);

            entity.ToTable("ai_analysis");

            entity.Property(e => e.AnalysisId).HasColumnName("analysis_id");
            entity.Property(e => e.AnalysisType).HasColumnName("analysis_type");
            entity.Property(e => e.ConfidenceScore).HasColumnName("confidence_score");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.Result).HasColumnName("result");

            entity.HasOne(d => d.Report).WithMany(p => p.AiAnalyses).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.ToTable("audit_log");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IpAddress).HasColumnName("ip_address");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId);

            entity.ToTable("chat_message");

            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.MessageText).HasColumnName("message_text");
            entity.Property(e => e.ReadStatus)
                .HasDefaultValue(0)
                .HasColumnName("read_status");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("sent_at");

            entity.HasOne(d => d.Report).WithMany(p => p.ChatMessages).HasForeignKey(d => d.ReportId);

            entity.HasOne(d => d.Sender).WithMany(p => p.ChatMessages).HasForeignKey(d => d.SenderId);
        });

        modelBuilder.Entity<ChatScreenshot>(entity =>
        {
            entity.HasKey(e => e.ScreenshotId);

            entity.ToTable("chat_screenshot");

            entity.Property(e => e.ScreenshotId).HasColumnName("screenshot_id");
            entity.Property(e => e.ExtractedText).HasColumnName("extracted_text");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.ReportId).HasColumnName("report_id");

            entity.HasOne(d => d.Report).WithMany(p => p.ChatScreenshots).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<Investigator>(entity =>
        {
            entity.ToTable("investigator");

            entity.HasIndex(e => e.UserId, "IX_investigator_user_id").IsUnique();

            entity.Property(e => e.InvestigatorId).HasColumnName("investigator_id");
            entity.Property(e => e.BadgeNumber).HasColumnName("badge_number");
            entity.Property(e => e.CasesSolved)
                .HasDefaultValue(0)
                .HasColumnName("cases_solved");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.Investigator).HasForeignKey<Investigator>(d => d.UserId);
        });

        modelBuilder.Entity<LinkedCase>(entity =>
        {
            entity.HasKey(e => e.LinkCaseId);

            entity.ToTable("linked_case");

            entity.Property(e => e.LinkCaseId).HasColumnName("link_case_id");
            entity.Property(e => e.LinkReason).HasColumnName("link_reason");
            entity.Property(e => e.ReportId1).HasColumnName("report_id_1");
            entity.Property(e => e.ReportId2).HasColumnName("report_id_2");
            entity.Property(e => e.SameStyle).HasColumnName("same_style");

            entity.HasOne(d => d.ReportId1Navigation).WithMany(p => p.LinkedCaseReportId1Navigations).HasForeignKey(d => d.ReportId1);

            entity.HasOne(d => d.ReportId2Navigation).WithMany(p => p.LinkedCaseReportId2Navigations).HasForeignKey(d => d.ReportId2);
        });

        modelBuilder.Entity<MaliciousLink>(entity =>
        {
            entity.HasKey(e => e.LinkId);

            entity.ToTable("malicious_link");

            entity.Property(e => e.LinkId).HasColumnName("link_id");
            entity.Property(e => e.IsBlacklisted)
                .HasDefaultValue(0)
                .HasColumnName("is_blacklisted");
            entity.Property(e => e.LinkUrl).HasColumnName("link_url");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.ServerCountry).HasColumnName("server_country");
            entity.Property(e => e.ThreatLevel).HasColumnName("threat_level");
            entity.Property(e => e.VpnDetected)
                .HasDefaultValue(0)
                .HasColumnName("vpn_detected");

            entity.HasOne(d => d.Report).WithMany(p => p.MaliciousLinks).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<MediaFile>(entity =>
        {
            entity.HasKey(e => e.MediaId);

            entity.ToTable("media_file");

            entity.Property(e => e.MediaId).HasColumnName("media_id");
            entity.Property(e => e.DeepfakeScore).HasColumnName("deepfake_score");
            entity.Property(e => e.ExifData).HasColumnName("exif_data");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.FileType).HasColumnName("file_type");
            entity.Property(e => e.ReportId).HasColumnName("report_id");

            entity.HasOne(d => d.Report).WithMany(p => p.MediaFiles).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("notification");

            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.ReadAt)
                .HasColumnType("TIMESTAMP")
                .HasColumnName("read_at");
            entity.Property(e => e.RecipientUserId).HasColumnName("recipient_user_id");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.SenderUserId).HasColumnName("sender_user_id");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.NotificationRecipientUsers)
                .HasForeignKey(d => d.RecipientUserId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Report).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SenderUser).WithMany(p => p.NotificationSenderUsers).HasForeignKey(d => d.SenderUserId);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.ToTable("report");

            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.CaseStage).HasColumnName("case_stage");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FinancialAmount).HasColumnName("financial_amount");
            entity.Property(e => e.InvestigatorId).HasColumnName("investigator_id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Priority)
                .HasDefaultValue("ãÊæÓØ")
                .HasColumnName("priority");
            entity.Property(e => e.ReportType).HasColumnName("report_type");
            entity.Property(e => e.ResidencyInfo).HasColumnName("residency_info");
            entity.Property(e => e.Status)
                .HasDefaultValue("ÞíÏ ÇáÇäÊÙÇÑ")
                .HasColumnName("status");
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("submitted_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Investigator).WithMany(p => p.Reports).HasForeignKey(d => d.InvestigatorId);

            entity.HasOne(d => d.User).WithMany(p => p.Reports).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<ReverseImageSearch>(entity =>
        {
            entity.HasKey(e => e.ReverseId);

            entity.ToTable("reverse_image_search");

            entity.Property(e => e.ReverseId).HasColumnName("reverse_id");
            entity.Property(e => e.MatchScore).HasColumnName("match_score");
            entity.Property(e => e.MediaId).HasColumnName("media_id");
            entity.Property(e => e.PotentialMatches).HasColumnName("potential_matches");

            entity.HasOne(d => d.Media).WithMany(p => p.ReverseImageSearches).HasForeignKey(d => d.MediaId);
        });

        modelBuilder.Entity<StylometryProfile>(entity =>
        {
            entity.HasKey(e => e.StyleId);

            entity.ToTable("stylometry_profile");

            entity.Property(e => e.StyleId).HasColumnName("style_id");
            entity.Property(e => e.KeyPhrases).HasColumnName("key_phrases");
            entity.Property(e => e.RepeatedWords).HasColumnName("repeated_words");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.SpellingErrors).HasColumnName("spelling_errors");
            entity.Property(e => e.SuspectedDialect).HasColumnName("suspected_dialect");

            entity.HasOne(d => d.Report).WithMany(p => p.StylometryProfiles).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<SuspectAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("suspect_account");

            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.AccountClassification).HasColumnName("account_classification");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.FollowersCount)
                .HasDefaultValue(0)
                .HasColumnName("followers_count");
            entity.Property(e => e.FollowingCount)
                .HasDefaultValue(0)
                .HasColumnName("following_count");
            entity.Property(e => e.IsBot)
                .HasDefaultValue(0)
                .HasColumnName("is_bot");
            entity.Property(e => e.PlatformName).HasColumnName("platform_name");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.Username).HasColumnName("username");
            entity.Property(e => e.UsernameChanges).HasColumnName("username_changes");

            entity.HasOne(d => d.Report).WithMany(p => p.SuspectAccounts).HasForeignKey(d => d.ReportId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user");

            entity.HasIndex(e => e.Email, "IX_user_email").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IqamaNumber).HasColumnName("iqama_number");
            entity.Property(e => e.NationalId).HasColumnName("national_id");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.ResidencyStatus).HasColumnName("residency_status");
            entity.Property(e => e.UserType).HasColumnName("user_type");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
