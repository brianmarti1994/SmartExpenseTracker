using Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Domain
{
    public class ExpenseTests
    {
        [Fact]
        public void Ctor_ShouldCreateExpense_WhenValid()
        {
            var e = new Expense(new DateOnly(2026, 1, 1), 10.5m, "Starbucks", "Food", "note");

            e.Amount.Should().Be(10.5m);
            e.Merchant.Should().Be("Starbucks");
            e.Category.Should().Be("Food");
            e.Notes.Should().Be("note");
            e.Date.Should().Be(new DateOnly(2026, 1, 1));
            e.Id.Should().NotBe(Guid.Empty);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void SetAmount_ShouldThrow_WhenAmountInvalid(decimal amount)
        {
            var e = new Expense(new DateOnly(2026, 1, 1), 1m, "A", "Cat");
            Action act = () => e.SetAmount(amount);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SetMerchant_ShouldThrow_WhenEmpty(string merchant)
        {
            var e = new Expense(new DateOnly(2026, 1, 1), 1m, "A", "Cat");
            Action act = () => e.SetMerchant(merchant!);
            act.Should().Throw<ArgumentException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SetCategory_ShouldDefaultToUncategorized_WhenBlank(string category)
        {
            var e = new Expense(new DateOnly(2026, 1, 1), 1m, "A", "Cat");
            e.SetCategory(category!);
            e.Category.Should().Be("Uncategorized");
        }

        [Fact]
        public void AttachReceipt_ShouldStorePathsAndText()
        {
            var e = new Expense(new DateOnly(2026, 1, 1), 1m, "A", "Cat");
            e.AttachReceipt("path.jpg", "OCR TEXT");

            e.ReceiptImagePath.Should().Be("path.jpg");
            e.OcrText.Should().Be("OCR TEXT");
        }
    }
}
