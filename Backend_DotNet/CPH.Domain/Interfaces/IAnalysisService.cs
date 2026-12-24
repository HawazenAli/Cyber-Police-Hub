using CPH.Domain.Entities;

namespace CPH.Domain.Interfaces;

public interface IAnalysisService
{
    Task<IEnumerable<object>> GetInvestigatorsAsync();
    Task<IEnumerable<AiAnalysis>> GetAllAnalysesAsync();
    Task<AiAnalysis> SaveAnalysisAsync(string? reportId, string analysisType, double? confidenceScore, string result);
}
