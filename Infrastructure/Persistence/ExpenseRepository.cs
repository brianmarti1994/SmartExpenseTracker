using Application.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public sealed class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext _db;
        public ExpenseRepository(AppDbContext db) => _db = db;

        public Task<Expense?> GetAsync(Guid id, CancellationToken ct)
            => _db.Expenses.FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<IReadOnlyList<Expense>> GetByMonthAsync(int year, int month, CancellationToken ct)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1);

            return await _db.Expenses
                .Where(x => x.Date >= start && x.Date < end)
                .OrderByDescending(x => x.Date)
                .ToListAsync(ct);
        }

        public Task AddAsync(Expense expense, CancellationToken ct)
        {
            _db.Expenses.Add(expense);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Expense expense, CancellationToken ct)
        {
            _db.Expenses.Update(expense);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Expense expense, CancellationToken ct)
        {
            _db.Expenses.Remove(expense);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
    }
}
