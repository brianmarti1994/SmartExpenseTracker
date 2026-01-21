using Application.Contracts;
using Application.Services;
using Domain.Entities;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Application
{
    public class BudgetAlertServiceTests
    {
        [Fact]
        public async Task CheckAsync_ShouldReturnNoBudget_WhenNoBudgetSet()
        {
            var expenseRepo = new Mock<IExpenseRepository>();
            var budgetRepo = new Mock<IBudgetRepository>();

            expenseRepo.Setup(r => r.GetByMonthAsync(2026, 1, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new List<Expense> {
                       new(new DateOnly(2026,1,1), 50, "A", "Food"),
                       new(new DateOnly(2026,1,2), 10, "B", "Food")
                       });

            budgetRepo.Setup(r => r.GetAsync(2026, 1, It.IsAny<CancellationToken>()))
                     .ReturnsAsync((Budget?)null);

            var svc = new BudgetAlertService(budgetRepo.Object, expenseRepo.Object);

            var (over, total, limit) = await svc.CheckAsync(2026, 1, default);

            over.Should().BeFalse();
            total.Should().Be(60m);
            limit.Should().BeNull();
        }

        [Fact]
        public async Task CheckAsync_ShouldReturnOverBudget_WhenTotalExceedsLimit()
        {
            var expenseRepo = new Mock<IExpenseRepository>();
            var budgetRepo = new Mock<IBudgetRepository>();

            expenseRepo.Setup(r => r.GetByMonthAsync(2026, 1, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new List<Expense> {
                       new(new DateOnly(2026,1,1), 60, "A", "Food"),
                       new(new DateOnly(2026,1,2), 50, "B", "Food")
                       });

            budgetRepo.Setup(r => r.GetAsync(2026, 1, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new Budget(2026, 1, 100));

            var svc = new BudgetAlertService(budgetRepo.Object, expenseRepo.Object);

            var (over, total, limit) = await svc.CheckAsync(2026, 1, default);

            over.Should().BeTrue();
            total.Should().Be(110m);
            limit.Should().Be(100m);
        }

        [Fact]
        public async Task CheckAsync_ShouldReturnNotOverBudget_WhenTotalWithinLimit()
        {
            var expenseRepo = new Mock<IExpenseRepository>();
            var budgetRepo = new Mock<IBudgetRepository>();

            expenseRepo.Setup(r => r.GetByMonthAsync(2026, 1, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new List<Expense> {
                       new(new DateOnly(2026,1,1), 40, "A", "Food")
                       });

            budgetRepo.Setup(r => r.GetAsync(2026, 1, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new Budget(2026, 1, 100));

            var svc = new BudgetAlertService(budgetRepo.Object, expenseRepo.Object);

            var (over, total, limit) = await svc.CheckAsync(2026, 1, default);

            over.Should().BeFalse();
            total.Should().Be(40m);
            limit.Should().Be(100m);
        }
    }
}
