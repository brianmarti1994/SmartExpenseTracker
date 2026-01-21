using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class Expense
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public DateOnly Date { get; private set; }
        public decimal Amount { get; private set; }
        public string Merchant { get; private set; } = "";
        public string Notes { get; private set; } = "";
        public string Category { get; private set; } = "Uncategorized";

        // Optional: store original receipt image path + OCR text for audit
        public string? ReceiptImagePath { get; private set; }
        public string? OcrText { get; private set; }

        private Expense() { } // EF

        public Expense(DateOnly date, decimal amount, string merchant, string category, string notes = "")
        {
            SetDate(date);
            SetAmount(amount);
            SetMerchant(merchant);
            SetCategory(category);
            SetNotes(notes);
        }

        public void SetDate(DateOnly date) => Date = date;

        public void SetAmount(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be > 0");
            Amount = amount;
        }

        public void SetMerchant(string merchant)
        {
            if (string.IsNullOrWhiteSpace(merchant)) throw new ArgumentException("Merchant required", nameof(merchant));
            Merchant = merchant.Trim();
        }

        public void SetCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) category = "Uncategorized";
            Category = category.Trim();
        }

        public void SetNotes(string notes) => Notes = (notes ?? "").Trim();

        public void AttachReceipt(string imagePath, string ocrText)
        {
            ReceiptImagePath = imagePath;
            OcrText = ocrText;
        }
    }
}
