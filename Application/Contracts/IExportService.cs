using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IExportService
    {
        Task<byte[]> ExportCsvAsync(IReadOnlyList<Expense> expenses, CancellationToken ct);
        Task<byte[]> ExportPdfAsync(IReadOnlyList<Expense> expenses, int year, int month, CancellationToken ct);
    }
}
