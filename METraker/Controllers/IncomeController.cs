using METraker.Data;
using METraker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace METraker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IncomeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IncomeController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL INCOMES
        [HttpGet]
        public IActionResult GetIncomes()
        {
            var incomes = _context.Incomes.ToList();

            return Ok(incomes);
        }

        // ADD INCOME
        [HttpPost]
        public IActionResult AddIncome(Income income)
        {
            _context.Incomes.Add(income);

            _context.SaveChanges();

            return Ok(income);
        }

        // UPDATE INCOME
        [HttpPut("{id}")]
        public IActionResult UpdateIncome(int id, Income updatedIncome)
        {
            var income = _context.Incomes.Find(id);

            if (income == null)
            {
                return NotFound();
            }

            income.Title = updatedIncome.Title;
            income.Amount = updatedIncome.Amount;
            income.Source = updatedIncome.Source;
            income.IncomeDate = updatedIncome.IncomeDate;
            income.Description = updatedIncome.Description;

            _context.SaveChanges();

            return Ok(income);
        }

        // DELETE INCOME
        [HttpDelete("{id}")]
        public IActionResult DeleteIncome(int id)
        {
            var income = _context.Incomes.Find(id);

            if (income == null)
            {
                return NotFound();
            }

            _context.Incomes.Remove(income);

            _context.SaveChanges();

            return Ok();
        }
    }
}