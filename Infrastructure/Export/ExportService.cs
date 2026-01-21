using CsvHelper;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Application.Contracts;
using Domain.Entities;
using System.Globalization;

namespace Infrastructure.Export
{
    public sealed class ExportService : IExportService
    {
        public Task<byte[]> ExportCsvAsync(IReadOnlyList<Expense> expenses, CancellationToken ct)
        {
            using var ms = new MemoryStream();
            using var sw = new StreamWriter(ms);
            using var csv = new CsvWriter(sw, CultureInfo.InvariantCulture);

            csv.WriteField("Date");
            csv.WriteField("Amount");
            csv.WriteField("Merchant");
            csv.WriteField("Category");
            csv.WriteField("Notes");
            csv.NextRecord();

            foreach (var e in expenses)
            {
                csv.WriteField(e.Date.ToString("yyyy-MM-dd"));
                csv.WriteField(e.Amount);
                csv.WriteField(e.Merchant);
                csv.WriteField(e.Category);
                csv.WriteField(e.Notes);
                csv.NextRecord();
            }

            sw.Flush();
            return Task.FromResult(ms.ToArray());
        }

        public Task<byte[]> ExportPdfAsync(IReadOnlyList<Expense> expenses, int year, int month, CancellationToken ct)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var total = expenses.Sum(x => x.Amount);
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(24);
                    page.Header().Text($"Expense Report - {year:D4}-{month:D2}").FontSize(18).SemiBold();
                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Total: {total:C}");
                        col.Item().LineHorizontal(1);

                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(2); // date
                                c.RelativeColumn(2); // merchant
                                c.RelativeColumn(2); // category
                                c.RelativeColumn(1); // amount
                            });

                            t.Header(h =>
                            {
                                h.Cell().Text("Date").SemiBold();
                                h.Cell().Text("Merchant").SemiBold();
                                h.Cell().Text("Category").SemiBold();
                                h.Cell().Text("Amount").SemiBold();
                            });

                            foreach (var e in expenses)
                            {
                                t.Cell().Text(e.Date.ToString("yyyy-MM-dd"));
                                t.Cell().Text(e.Merchant);
                                t.Cell().Text(e.Category);
                                t.Cell().Text(e.Amount.ToString("C"));
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTimeOffset.Now.ToString("u"));
                    });
                });
            });

            var bytes = doc.GeneratePdf();
            return Task.FromResult(bytes);
        }
    }
}
