using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IBudgetRepository
    {
        Task<Budget?> GetAsync(int year, int month, CancellationToken ct);
        Task UpsertAsync(Budget budget, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
