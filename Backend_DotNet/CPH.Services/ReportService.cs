using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Services;

public class ReportService : IReportService
{
    private readonly IGenericRepository<Report> _reportRepository;

    public ReportService(IGenericRepository<Report> reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public async Task<IEnumerable<Report>> GetAllReportsAsync()
    {
        var reports = await _reportRepository.GetAllAsync();
        return reports.OrderByDescending(r => r.SubmittedAt);
    }

    public async Task<Report> CreateReportAsync(string? userId, string? reportType, string? description, double? financialAmount, string? residencyInfo, string? suspectLink)
    {
        var report = new Report
        {
            ReportId = Guid.NewGuid().ToString(),
            UserId = userId,
            ReportType = reportType,
            Description = description,
            FinancialAmount = financialAmount,
            ResidencyInfo = residencyInfo,
            Notes = suspectLink,
            Status = "قيد المراجعة",
            Priority = "متوسط",
            CaseStage = "جديد",
            SubmittedAt = DateTime.UtcNow
        };

        await _reportRepository.AddAsync(report);
        await _reportRepository.SaveChangesAsync();
        return report;
    }

    public async Task<Report?> UpdateStatusAsync(string id, string status)
    {
        var report = await _reportRepository.GetByIdAsync(id);
        if (report == null) return null;

        report.Status = status;
        _reportRepository.Update(report);
        await _reportRepository.SaveChangesAsync();
        return report;
    }

    public async Task<Report?> UpdateAdminDetailsAsync(string id, string? status, string? caseStage, string? notes, string? investigatorId)
    {
        var report = await _reportRepository.GetByIdAsync(id);
        if (report == null) return null;

        if (!string.IsNullOrEmpty(status)) report.Status = status;
        if (caseStage != null) report.CaseStage = caseStage;
        if (notes != null) report.Notes = notes;
        if (investigatorId != null) report.InvestigatorId = investigatorId;

        _reportRepository.Update(report);
        await _reportRepository.SaveChangesAsync();
        return report;
    }
}
