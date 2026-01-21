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
    public class ExpenseRepositoryTests
    {
        [Fact]
        public async Task AddAndGetAsync_ShouldPersistExpense()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new ExpenseRepository(db.Db);

            var e = new Expense(new DateOnly(2026, 1, 15), 25m, "Amazon", "Shopping", "Book");
            await repo.AddAsync(e, default);
            await repo.SaveChangesAsync(default);

            var loaded = await repo.GetAsync(e.Id, default);
            loaded.Should().NotBeNull();
            loaded!.Merchant.Should().Be("Amazon");
            loaded.Amount.Should().Be(25m);
        }

        [Fact]
        public async Task GetByMonthAsync_ShouldReturnOnlyMatchingMonth()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new ExpenseRepository(db.Db);

            var jan = new Expense(new DateOnly(2026, 1, 1), 10m, "A", "Food");
            var feb = new Expense(new DateOnly(2026, 2, 1), 20m, "B", "Food");

            await repo.AddAsync(jan, default);
            await repo.AddAsync(feb, default);
            await repo.SaveChangesAsync(default);

            var listJan = await repo.GetByMonthAsync(2026, 1, default);

            listJan.Should().HaveCount(1);
            listJan[0].Date.Month.Should().Be(1);
            listJan[0].Amount.Should().Be(10m);
        }

        [Fact]
        public async Task UpdateAsync_ShouldPersistChanges()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new ExpenseRepository(db.Db);

            var e = new Expense(new DateOnly(2026, 1, 1), 10m, "A", "Food");
            await repo.AddAsync(e, default);
            await repo.SaveChangesAsync(default);

            e.SetAmount(99m);
            e.SetMerchant("Updated");
            await repo.UpdateAsync(e, default);
            await repo.SaveChangesAsync(default);

            var loaded = await repo.GetAsync(e.Id, default);
            loaded!.Amount.Should().Be(99m);
            loaded.Merchant.Should().Be("Updated");
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemove()
        {
            await using var db = new SqliteInMemoryDb();
            var repo = new ExpenseRepository(db.Db);

            var e = new Expense(new DateOnly(2026, 1, 1), 10m, "A", "Food");
            await repo.AddAsync(e, default);
            await repo.SaveChangesAsync(default);

            await repo.DeleteAsync(e, default);
            await repo.SaveChangesAsync(default);

            var loaded = await repo.GetAsync(e.Id, default);
            loaded.Should().BeNull();
        }
    }
}
