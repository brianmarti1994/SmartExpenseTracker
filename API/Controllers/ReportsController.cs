using Application.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    [ApiController]
    [Route("api/reports")]
    public sealed class ReportsController : ControllerBase
    {
        private readonly IExpenseRepository _expenses;
        private readonly IExportService _export;

        public ReportsController(IExpenseRepository expenses, IExportService export)
        {
            _expenses = expenses;
            _export = export;
        }

        [HttpGet("{year:int}/{month:int}/summary")]
        public async Task<ActionResult> Summary(int year, int month, CancellationToken ct)
        {
            var list = await _expenses.GetByMonthAsync(year, month, ct);
            var byCategory = list
                .GroupBy(x => x.Category)
                .Select(g => new { category = g.Key, total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.total);

            return Ok(new
            {
                year,
                month,
                total = list.Sum(x => x.Amount),
                byCategory
            });
        }

        [HttpGet("{year:int}/{month:int}/export/csv")]
        public async Task<IActionResult> ExportCsv(int year, int month, CancellationToken ct)
        {
            var list = await _expenses.GetByMonthAsync(year, month, ct);
            var bytes = await _export.ExportCsvAsync(list, ct);
            return File(bytes, "text/csv", $"expenses-{year:D4}-{month:D2}.csv");
        }

        [HttpGet("{year:int}/{month:int}/export/pdf")]
        public async Task<IActionResult> ExportPdf(int year, int month, CancellationToken ct)
        {
            var list = await _expenses.GetByMonthAsync(year, month, ct);
            var bytes = await _export.ExportPdfAsync(list, year, month, ct);
            return File(bytes, "application/pdf", $"expenses-{year:D4}-{month:D2}.pdf");
        }
    }
}
