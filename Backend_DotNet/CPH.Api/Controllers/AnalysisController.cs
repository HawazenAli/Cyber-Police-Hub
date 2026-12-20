using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CPH.Api.Models;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalysisController : ControllerBase
    {
        private readonly CphDbContext _context;

        public AnalysisController(CphDbContext context)
        {
            _context = context;
        }

        // جلب قائمة المحققين لصفحة الإدارة
        [HttpGet("investigators")]
        public async Task<IActionResult> GetInvestigators()
        {
            var list = await _context.Users
                .Where(u => u.UserType == "investigator")
                .Select(u => new { u.UserId, u.FullName, u.Email })
                .ToListAsync();
            return Ok(list);
        }

        // جلب نتائج التحليل المحفوظة
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AiAnalysis>>> GetAnalyses()
        {
            return await _context.AiAnalyses
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        // حفظ نتيجة تحليل جديدة
        [HttpPost]
        public async Task<IActionResult> SaveAnalysis([FromBody] SaveAnalysisDto request)
        {
            var item = new AiAnalysis
            {
                AnalysisId = Guid.NewGuid().ToString(),
                ReportId = request.ReportId,
                AnalysisType = request.AnalysisType,
                ConfidenceScore = request.ConfidenceScore,
                Result = request.Result,
                CreatedAt = DateTime.UtcNow
            };

            _context.AiAnalyses.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }
    }

    public class SaveAnalysisDto
    {
        public string? ReportId { get; set; }
        public string AnalysisType { get; set; } = null!;
        public double? ConfidenceScore { get; set; }
        public string Result { get; set; } = null!;
    }
}