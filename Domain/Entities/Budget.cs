using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class Budget
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public int Year { get; private set; }
        public int Month { get; private set; } // 1-12
        public decimal Limit { get; private set; }

        private Budget() { }

        public Budget(int year, int month, decimal limit)
        {
            if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
            if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
            Year = year;
            Month = month;
            Limit = limit;
        }

        public void UpdateLimit(decimal limit)
        {
            if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
            Limit = limit;
        }
    }
}
