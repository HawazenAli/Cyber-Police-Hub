using CPH.Domain.Entities;

namespace CPH.Domain.Interfaces;

public interface IReportService
{
    Task<IEnumerable<Report>> GetAllReportsAsync();
    Task<Report> CreateReportAsync(string? userId, string? reportType, string? description, double? financialAmount, string? residencyInfo, string? suspectLink);
    Task<Report?> UpdateStatusAsync(string id, string status);
    Task<Report?> UpdateAdminDetailsAsync(string id, string? status, string? caseStage, string? notes, string? investigatorId);
}
