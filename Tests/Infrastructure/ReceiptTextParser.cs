using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Tests.Infrastructure
{
    public static class ReceiptTextParser
    {
        public static string GuessMerchant(string text)
        {
            var line = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                           .FirstOrDefault();
            if (string.IsNullOrWhiteSpace(line)) return "Unknown";
            return line.Length > 50 ? line[..50] : line;
        }

        public static decimal? GuessTotal(string text)
        {
            var rx = new Regex(@"(TOTAL|AMOUNT|BALANCE)\s*[:\-]?\s*\$?\s*(\d+[.,]\d{2})",
                RegexOptions.IgnoreCase);

            var m = rx.Matches(text).Cast<Match>().LastOrDefault();
            if (m is null) return null;

            var v = m.Groups[2].Value.Replace(",", ".");
            return decimal.TryParse(v,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var d) ? d : null;
        }

        public static DateOnly? GuessDate(string text)
        {
            var rx = new Regex(@"\b(\d{4}[-/]\d{2}[-/]\d{2})\b|\b(\d{2}[-/]\d{2}[-/]\d{4})\b");
            var m = rx.Match(text);
            if (!m.Success) return null;

            return DateOnly.TryParse(m.Value, out var d) ? d : null;
        }
    }
}
