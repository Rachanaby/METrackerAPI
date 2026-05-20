using METraker.Models;
using Microsoft.EntityFrameworkCore;

namespace METraker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Expense> Expenses { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Income> Incomes { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<MonthlyBudget> MonthlyBudgets { get; set; }
    }
}