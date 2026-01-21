using API.Contracts;
using Application.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/receipts")]
    public sealed class ReceiptsController : ControllerBase
    {
        private readonly IReceiptScanner _scanner;
        private readonly IExpenseRepository _expenses;

        public ReceiptsController(IReceiptScanner scanner, IExpenseRepository expenses)
        {
            _scanner = scanner;
            _expenses = expenses;
        }

        [HttpPost("scan")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<ActionResult> Scan([FromForm] ReceiptScanRequest request, CancellationToken ct)
        {
            if (request.File is null || request.File.Length == 0)
                return BadRequest("Empty file");

            await using var stream = request.File.OpenReadStream();
            var result = await _scanner.ScanAsync(stream, request.File.FileName, ct);
            return Ok(result);
        }

        [HttpPost("scan-and-create")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<ActionResult> ScanAndCreate([FromForm] ReceiptScanRequest request, CancellationToken ct)
        {
            if (request.File is null || request.File.Length == 0)
                return BadRequest("Empty file");

            await using var stream = request.File.OpenReadStream();
            var r = await _scanner.ScanAsync(stream, request.File.FileName, ct);

            if (r.Total is null) return BadRequest("Could not detect total");

            var date = r.Date ?? DateOnly.FromDateTime(DateTime.UtcNow);

            var e = new Domain.Entities.Expense(
                date: date,
                amount: r.Total.Value,
                merchant: string.IsNullOrWhiteSpace(r.Merchant) ? "Unknown" : r.Merchant,
                category: r.SuggestedCategory ?? "Uncategorized",
                notes: "Created from receipt scan"
            );

            await _expenses.AddAsync(e, ct);
            await _expenses.SaveChangesAsync(ct);

            return Ok(e);
        }
    }
}
