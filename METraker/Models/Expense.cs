using System.ComponentModel.DataAnnotations;

namespace METraker.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        public string Title { get; set; }

        public decimal Amount { get; set; }

        public string Category { get; set; }

        public DateTime ExpenseDate { get; set; }

        public string Description { get; set; }
    }
}
