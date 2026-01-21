using Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Domain
{
    public class BudgetTests
    {
        [Fact]
        public void Ctor_ShouldCreate_WhenValid()
        {
            var b = new Budget(2026, 1, 100m);
            b.Year.Should().Be(2026);
            b.Month.Should().Be(1);
            b.Limit.Should().Be(100m);
            b.Id.Should().NotBe(Guid.Empty);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(13)]
        public void Ctor_ShouldThrow_WhenMonthInvalid(int month)
        {
            Action act = () => new Budget(2026, month, 10m);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Ctor_ShouldThrow_WhenLimitInvalid(decimal limit)
        {
            Action act = () => new Budget(2026, 1, limit);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void UpdateLimit_ShouldThrow_WhenInvalid(decimal limit)
        {
            var b = new Budget(2026, 1, 10m);
            Action act = () => b.UpdateLimit(limit);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void UpdateLimit_ShouldUpdate_WhenValid()
        {
            var b = new Budget(2026, 1, 10m);
            b.UpdateLimit(99m);
            b.Limit.Should().Be(99m);
        }
    }
}
