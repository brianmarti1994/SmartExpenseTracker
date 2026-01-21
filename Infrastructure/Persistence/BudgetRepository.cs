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
    public sealed class BudgetRepository : IBudgetRepository
    {
        private readonly AppDbContext _db;
        public BudgetRepository(AppDbContext db) => _db = db;

        public Task<Budget?> GetAsync(int year, int month, CancellationToken ct)
            => _db.Budgets.FirstOrDefaultAsync(x => x.Year == year && x.Month == month, ct);

        public async Task UpsertAsync(Budget budget, CancellationToken ct)
        {
            var existing = await GetAsync(budget.Year, budget.Month, ct);
            if (existing is null) _db.Budgets.Add(budget);
            else existing.UpdateLimit(budget.Limit);
        }

        public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
    }
}
