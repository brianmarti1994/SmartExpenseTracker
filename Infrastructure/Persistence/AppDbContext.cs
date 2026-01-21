using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<Budget> Budgets => Set<Budget>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Expense>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
                b.Property(x => x.Merchant).HasMaxLength(200);
                b.Property(x => x.Category).HasMaxLength(100);
                b.Property(x => x.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<Budget>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Year, x.Month }).IsUnique();
                b.Property(x => x.Limit).HasColumnType("decimal(18,2)");
            });
        }
    }
}
