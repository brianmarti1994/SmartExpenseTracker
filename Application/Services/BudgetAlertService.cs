using Application.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public sealed class BudgetAlertService
    {
        private readonly IBudgetRepository _budgets;
        private readonly IExpenseRepository _expenses;

        public BudgetAlertService(IBudgetRepository budgets, IExpenseRepository expenses)
        {
            _budgets = budgets;
            _expenses = expenses;
        }

        public async Task<(bool overBudget, decimal total, decimal? limit)> CheckAsync(int year, int month, CancellationToken ct)
        {
            var b = await _budgets.GetAsync(year, month, ct);
            var list = await _expenses.GetByMonthAsync(year, month, ct);
            var total = list.Sum(x => x.Amount);
            if (b is null) return (false, total, null);
            return (total > b.Limit, total, b.Limit);
        }
    }
}
