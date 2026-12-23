using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Aidat raporu isteğini ReportService'e iletir. Hesap arayüzde değil burada yapılır.
[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    // Örnek: /api/reports/getDueReport?months=3&weeks=4  (to verilmezse bu ay)
    [HttpGet("getDueReport")]
    public ActionResult<DueReportDto> GetDueReport(int months = 1, int weeks = 4, string? to = null)
    {
        return Ok(service.GetDueReport(months, weeks, to));
    }
}
