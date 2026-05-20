using METraker.Data;
using METraker.Models;
using METraker.Data;
using METraker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace METracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL EXPENSES
        [HttpGet]
        public IActionResult GetExpenses()
        {
            var expenses = _context.Expenses.ToList();

            return Ok(expenses);
        }

        // ADD EXPENSE
        [HttpPost]
        public IActionResult AddExpense(Expense expense)
        {
            _context.Expenses.Add(expense);

            _context.SaveChanges();

            return Ok(expense);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateExpense(int id, Expense updatedExpense)
        {
            var expense = _context.Expenses.Find(id);

            if (expense == null)
            {
                return NotFound();
            }

            expense.Title = updatedExpense.Title;
            expense.Amount = updatedExpense.Amount;
            expense.Category = updatedExpense.Category;
            expense.ExpenseDate = updatedExpense.ExpenseDate;
            expense.Description = updatedExpense.Description;

            _context.SaveChanges();

            return Ok(expense);
        }

        // DELETE EXPENSE
        [HttpDelete("{id}")]
        public IActionResult DeleteExpense(int id)
        {
            var expense = _context.Expenses.Find(id);

            if (expense == null)
            {
                return NotFound();
            }

            _context.Expenses.Remove(expense);

            _context.SaveChanges();

            return Ok();
        }
    }
}