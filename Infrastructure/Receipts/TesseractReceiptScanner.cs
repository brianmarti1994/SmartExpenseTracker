using Application.Contracts;
using Infrastructure.ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Tesseract;

namespace Infrastructure.Receipts
{
    public sealed class TesseractReceiptScanner : IReceiptScanner
    {
        private readonly CategoryModel _model;

        // Expect tessdata files in: ./tessdata (eng.traineddata etc)
        private readonly string _tessDataPath;

        public TesseractReceiptScanner(CategoryModel model, string tessDataPath)
        {
            _model = model;
            _tessDataPath = tessDataPath;
        }

        public async Task<ReceiptScanResult> ScanAsync(Stream imageStream, string fileName, CancellationToken ct)
        {
            // Load stream into byte[]
            using var ms = new MemoryStream();
            await imageStream.CopyToAsync(ms, ct);
            var bytes = ms.ToArray();

            string text;
            using (var engine = new TesseractEngine(_tessDataPath, "eng", EngineMode.Default))
            using (var pix = Pix.LoadFromMemory(bytes))
            using (var page = engine.Process(pix))
            {
                text = page.GetText() ?? "";
            }

            var merchant = GuessMerchant(text);
            var total = GuessTotal(text);
            var date = GuessDate(text);

            var suggestedCategory = _model.Predict($"{merchant} {text}");

            return new ReceiptScanResult(text, merchant, total, date, suggestedCategory);
        }

        private static string GuessMerchant(string text)
        {
            // naive: first non-empty line
            var line = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                           .FirstOrDefault();
            return string.IsNullOrWhiteSpace(line) ? "Unknown" : line.Length > 50 ? line[..50] : line;
        }

        private static decimal? GuessTotal(string text)
        {
            // match common totals: "TOTAL 12.34" or "AMOUNT 12.34"
            var rx = new Regex(@"(TOTAL|AMOUNT|BALANCE)\s*[:\-]?\s*\$?\s*(\d+[.,]\d{2})", RegexOptions.IgnoreCase);
            var m = rx.Matches(text).Cast<Match>().LastOrDefault();
            if (m is null) return null;
            var v = m.Groups[2].Value.Replace(",", ".");
            return decimal.TryParse(v, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : null;
        }

        private static DateOnly? GuessDate(string text)
        {
            // match yyyy-mm-dd or dd/mm/yyyy
            var rx = new Regex(@"\b(\d{4}[-/]\d{2}[-/]\d{2})\b|\b(\d{2}[-/]\d{2}[-/]\d{4})\b");
            var m = rx.Match(text);
            if (!m.Success) return null;

            if (DateOnly.TryParse(m.Value, out var d)) return d;
            return null;
        }
    }
}
