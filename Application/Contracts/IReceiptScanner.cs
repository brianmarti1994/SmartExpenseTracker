using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public sealed record ReceiptScanResult(
    string RawText,
    string Merchant,
    decimal? Total,
    DateOnly? Date,
    string? SuggestedCategory
);

    public interface IReceiptScanner
    {
        Task<ReceiptScanResult> ScanAsync(Stream imageStream, string fileName, CancellationToken ct);
    }
}
