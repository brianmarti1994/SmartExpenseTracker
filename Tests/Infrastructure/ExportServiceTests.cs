using Domain.Entities;
using FluentAssertions;
using Infrastructure.Export;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Infrastructure
{
    public class ExportServiceTests
    {
        [Fact]
        public async Task ExportCsvAsync_ShouldGenerateCsv_WithHeadersAndRows()
        {
            var svc = new ExportService();
            var list = new List<Expense>
        {
            new(new DateOnly(2026,1,1), 10.25m, "Starbucks", "Food & Dining", "Latte"),
            new(new DateOnly(2026,1,2), 50m, "Uber", "Transportation", "")
        };

            var bytes = await svc.ExportCsvAsync(list, default);

            bytes.Should().NotBeNull();
            bytes.Length.Should().BeGreaterThan(10);

            var text = Encoding.UTF8.GetString(bytes);
            text.Should().Contain("Date,Amount,Merchant,Category,Notes");
            text.Should().Contain("2026-01-01");
            text.Should().Contain("Starbucks");
            text.Should().Contain("Uber");
        }

        [Fact]
        public async Task ExportPdfAsync_ShouldGenerateNonEmptyPdf()
        {
            var svc = new ExportService();
            var list = new List<Expense>
        {
            new(new DateOnly(2026,1,1), 10.25m, "Starbucks", "Food & Dining", "Latte"),
        };

            var bytes = await svc.ExportPdfAsync(list, 2026, 1, default);

            bytes.Should().NotBeNull();
            bytes.Length.Should().BeGreaterThan(1000); // PDF typically > 1KB
            bytes.Take(4).ToArray().Should().Equal("%PDF"u8.ToArray()); // PDF header
        }
    }
}
