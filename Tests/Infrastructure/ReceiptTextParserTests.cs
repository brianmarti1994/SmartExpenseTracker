using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Infrastructure
{
    public class ReceiptTextParserTests
    {
        [Fact]
        public void GuessMerchant_ShouldReturnFirstNonEmptyLine()
        {
            var text = "\n\nSTARBUCKS\n123 STREET\nTOTAL 5.99";
            ReceiptTextParser.GuessMerchant(text).Should().Be("STARBUCKS");
        }

        [Fact]
        public void GuessMerchant_ShouldReturnUnknown_WhenEmpty()
        {
            ReceiptTextParser.GuessMerchant("").Should().Be("Unknown");
            ReceiptTextParser.GuessMerchant("   \n  ").Should().Be("Unknown");
        }

        [Theory]
        [InlineData("TOTAL 12.34", 12.34)]
        [InlineData("AMOUNT: $9.99", 9.99)]
        [InlineData("BALANCE - 100,50", 100.50)]
        public void GuessTotal_ShouldParseTotals(string input, double expected)
        {
            var total = ReceiptTextParser.GuessTotal(input);
            total.Should().NotBeNull();
            total!.Value.Should().Be((decimal)expected);
        }

        [Fact]
        public void GuessTotal_ShouldReturnLastTotal_WhenMultiple()
        {
            var text = "TOTAL 1.00\nsomething\nTOTAL 2.50";
            ReceiptTextParser.GuessTotal(text).Should().Be(2.50m);
        }

        [Fact]
        public void GuessTotal_ShouldReturnNull_WhenNotFound()
        {
            ReceiptTextParser.GuessTotal("HELLO NO TOTAL HERE").Should().BeNull();
        }

        [Theory]
        [InlineData("Date 2026-01-20", "2026-01-20")]
        [InlineData("20/01/2026", "2026-01-20")]
        public void GuessDate_ShouldParse(string input, string expectedIso)
        {
            var d = ReceiptTextParser.GuessDate(input);
            d.Should().NotBeNull();
            d!.Value.ToString("yyyy-MM-dd").Should().Be(expectedIso);
        }

        [Fact]
        public void GuessDate_ShouldReturnNull_WhenNoDate()
        {
            ReceiptTextParser.GuessDate("NO DATE").Should().BeNull();
        }
    }
}
