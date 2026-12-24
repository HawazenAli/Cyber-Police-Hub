using Microsoft.AspNetCore.Mvc;
using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalysisController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;

        public AnalysisController(IAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        [HttpGet("investigators")]
        public async Task<IActionResult> GetInvestigators()
        {
            var list = await _analysisService.GetInvestigatorsAsync();
            return Ok(list);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AiAnalysis>>> GetAnalyses()
        {
            var analyses = await _analysisService.GetAllAnalysesAsync();
            return Ok(analyses);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAnalysis([FromBody] SaveAnalysisDto request)
        {
            var item = await _analysisService.SaveAnalysisAsync(
                request.ReportId,
                request.AnalysisType,
                request.ConfidenceScore,
                request.Result);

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
