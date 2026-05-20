namespace METraker.Models
{
    public class MonthlyBudget
    {
        public int MonthlyBudgetId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public decimal BudgetAmount { get; set; }
    }
}
