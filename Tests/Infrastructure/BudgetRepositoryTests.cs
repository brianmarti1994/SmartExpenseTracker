using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Helpers;

namespace Tests.Infrastructure
{
    public class BudgetRepositoryTests
    {
        [Fact]
        public async Task UpsertAsync_ShouldInsert_WhenNotExists()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new BudgetRepository(db.Db);

            var b = new Budget(2026, 1, 100m);
            await repo.UpsertAsync(b, default);
            await repo.SaveChangesAsync(default);

            var loaded = await repo.GetAsync(2026, 1, default);
            loaded.Should().NotBeNull();
            loaded!.Limit.Should().Be(100m);
        }

        [Fact]
        public async Task UpsertAsync_ShouldUpdate_WhenExists()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new BudgetRepository(db.Db);

            await repo.UpsertAsync(new Budget(2026, 1, 100m), default);
            await repo.SaveChangesAsync(default);

            await repo.UpsertAsync(new Budget(2026, 1, 250m), default);
            await repo.SaveChangesAsync(default);

            var loaded = await repo.GetAsync(2026, 1, default);
            loaded!.Limit.Should().Be(250m);
        }
    }
}
