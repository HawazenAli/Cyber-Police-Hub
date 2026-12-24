using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Services;

public class AnalysisService : IAnalysisService
{
    private readonly IGenericRepository<AiAnalysis> _analysisRepository;
    private readonly IGenericRepository<User> _userRepository;

    public AnalysisService(
        IGenericRepository<AiAnalysis> analysisRepository,
        IGenericRepository<User> userRepository)
    {
        _analysisRepository = analysisRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<object>> GetInvestigatorsAsync()
    {
        var users = await _userRepository.FindAsync(u => u.UserType == "investigator");
        return users.Select(u => new { u.UserId, u.FullName, u.Email });
    }

    public async Task<IEnumerable<AiAnalysis>> GetAllAnalysesAsync()
    {
        var analyses = await _analysisRepository.GetAllAsync();
        return analyses.OrderByDescending(a => a.CreatedAt);
    }

    public async Task<AiAnalysis> SaveAnalysisAsync(string? reportId, string analysisType, double? confidenceScore, string result)
    {
        var item = new AiAnalysis
        {
            AnalysisId = Guid.NewGuid().ToString(),
            ReportId = reportId,
            AnalysisType = analysisType,
            ConfidenceScore = confidenceScore,
            Result = result,
            CreatedAt = DateTime.UtcNow
        };

        await _analysisRepository.AddAsync(item);
        await _analysisRepository.SaveChangesAsync();
        return item;
    }
}
