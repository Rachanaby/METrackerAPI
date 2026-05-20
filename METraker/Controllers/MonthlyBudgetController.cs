using METraker.Data;
using METraker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace METraker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MonthlyBudgetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MonthlyBudgetController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL BUDGETS
        [HttpGet]
        public IActionResult GetBudgets()
        {
            var budgets = _context.MonthlyBudgets
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            return Ok(budgets);
        }

        // ADD BUDGET
        [HttpPost]
        public IActionResult AddBudget(MonthlyBudget budget)
        {
            _context.MonthlyBudgets.Add(budget);

            _context.SaveChanges();

            return Ok(budget);
        }

        // UPDATE BUDGET
        [HttpPut("{id}")]
        public IActionResult UpdateBudget(
            int id,
            MonthlyBudget updatedBudget)
        {
            var budget = _context.MonthlyBudgets.Find(id);

            if (budget == null)
            {
                return NotFound();
            }

            budget.Month = updatedBudget.Month;
            budget.Year = updatedBudget.Year;
            budget.BudgetAmount =
                updatedBudget.BudgetAmount;

            _context.SaveChanges();

            return Ok(budget);
        }

        // DELETE BUDGET
        [HttpDelete("{id}")]
        public IActionResult DeleteBudget(int id)
        {
            var budget = _context.MonthlyBudgets.Find(id);

            if (budget == null)
            {
                return NotFound();
            }

            _context.MonthlyBudgets.Remove(budget);

            _context.SaveChanges();

            return Ok();
        }
    }
}