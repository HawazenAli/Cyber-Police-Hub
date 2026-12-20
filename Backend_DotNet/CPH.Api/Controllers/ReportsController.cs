using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CPH.Api.Models;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly CphDbContext _context;

        public ReportsController(CphDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Report>>> GetReports()
        {
            return await _context.Reports
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportDto request)
        {
            var report = new Report
            {
                ReportId = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                ReportType = request.ReportType,
                Description = request.Description,
                FinancialAmount = request.FinancialAmount,
                ResidencyInfo = request.ResidencyInfo,
                Notes = request.SuspectLink,
                Status = "قيد الانتظار",
                Priority = "متوسطة",
                CaseStage = "جديد",
                SubmittedAt = DateTime.UtcNow
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(report);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateStatusDto request)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report == null) return NotFound(new { message = "البلاغ غير موجود" });

            report.Status = request.Status;
            await _context.SaveChangesAsync();
            return Ok(report);
        }

        // تحديث كامل من صفحة الإدارة (الحالة + مرحلة القضية + الملاحظات + المحقق)
        [HttpPut("{id}/admin")]
        public async Task<IActionResult> UpdateAdminDetails(string id, [FromBody] AdminUpdateDto request)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report == null) return NotFound(new { message = "البلاغ غير موجود" });

            if (!string.IsNullOrEmpty(request.Status)) report.Status = request.Status;
            if (request.CaseStage != null) report.CaseStage = request.CaseStage;
            if (request.Notes != null) report.Notes = request.Notes;
            if (request.InvestigatorId != null) report.InvestigatorId = request.InvestigatorId;

            await _context.SaveChangesAsync();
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