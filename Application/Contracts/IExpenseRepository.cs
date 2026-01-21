using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IExpenseRepository
    {
        Task<Expense?> GetAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Expense>> GetByMonthAsync(int year, int month, CancellationToken ct);
        Task AddAsync(Expense expense, CancellationToken ct);
        Task UpdateAsync(Expense expense, CancellationToken ct);
        Task DeleteAsync(Expense expense, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
