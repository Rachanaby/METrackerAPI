using METraker.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace METraker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET DASHBOARD SUMMARY
        [HttpGet]
        public IActionResult GetDashboardData()
        {
            // TOTAL EXPENSE
            var totalExpense = _context.Expenses
                .Sum(x => x.Amount);

            // TOTAL INCOME
            var totalIncome = _context.Incomes
                .Sum(x => x.Amount);

            // TOTAL USERS
            var totalUsers = _context.Users.Count();

            // CURRENT MONTH & YEAR
            var currentMonth = DateTime.Now.Month;

            var currentYear = DateTime.Now.Year;

            // CURRENT MONTH BUDGET
            var currentBudget = _context.MonthlyBudgets
                .FirstOrDefault(x =>
                    x.Month == currentMonth &&
                    x.Year == currentYear);

            // CURRENT MONTH EXPENSE
            var currentMonthExpense = _context.Expenses
                .Where(x =>
                    x.ExpenseDate.Month == currentMonth &&
                    x.ExpenseDate.Year == currentYear)
                .Sum(x => x.Amount);

            // REMAINING BUDGET
            var remainingBudget =
                (currentBudget?.BudgetAmount ?? 0)
                - currentMonthExpense;

            // RECENT EXPENSES
            var recentExpenses = _context.Expenses
                .OrderByDescending(x => x.ExpenseDate)
                .Take(5)
                .ToList();

            return Ok(new
            {
                totalExpense,
                totalIncome,

                monthlyBudget =
                    currentBudget?.BudgetAmount ?? 0,

                remainingBudget,

                totalUsers,

                recentExpenses
            });
        }
    }
}