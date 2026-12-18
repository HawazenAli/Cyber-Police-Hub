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

        // جلب كل البلاغات من قاعدة البيانات
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Report>>> GetReports()
        {
            return await _context.Reports.ToListAsync();
        }

        // إضافة بلاغ جديد
        [HttpPost]
        public async Task<ActionResult<Report>> CreateReport(Report report)
        {
            if (string.IsNullOrEmpty(report.ReportId))
            {
                report.ReportId = Guid.NewGuid().ToString();
            }

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(report);
        }
    }
}