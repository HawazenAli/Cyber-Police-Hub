using Microsoft.AspNetCore.Mvc;
using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Report>>> GetReports()
        {
            var reports = await _reportService.GetAllReportsAsync();
            return Ok(reports);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportDto request)
        {
            var report = await _reportService.CreateReportAsync(
                request.UserId,
                request.ReportType,
                request.Description,
                request.FinancialAmount,
                request.ResidencyInfo,
                request.SuspectLink);

            return Ok(report);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateStatusDto request)
        {
            var report = await _reportService.UpdateStatusAsync(id, request.Status);
            if (report == null) return NotFound(new { message = "البلاغ غير موجود" });
            return Ok(report);
        }

        [HttpPut("{id}/admin")]
        public async Task<IActionResult> UpdateAdminDetails(string id, [FromBody] AdminUpdateDto request)
        {
            var report = await _reportService.UpdateAdminDetailsAsync(
                id,
                request.Status,
                request.CaseStage,
                request.Notes,
                request.InvestigatorId);

            if (report == null) return NotFound(new { message = "البلاغ غير موجود" });
            return Ok(report);
        }
    }

    public class CreateReportDto
    {
        public string? UserId { get; set; }
        public string? ReportType { get; set; }
        public string? Description { get; set; }
        public double? FinancialAmount { get; set; }
        public string? ResidencyInfo { get; set; }
        public string? SuspectLink { get; set; }
    }

    public class UpdateStatusDto
    {
        public string Status { get; set; } = null!;
    }

    public class AdminUpdateDto
    {
        public string? Status { get; set; }
        public string? CaseStage { get; set; }
        public string? Notes { get; set; }
        public string? InvestigatorId { get; set; }
    }
}
