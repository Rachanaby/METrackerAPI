namespace METraker.Models
{
    public class Income
    {
        public int IncomeId { get; set; }

        public string Title { get; set; }

        public decimal Amount { get; set; }

        public string Source { get; set; }

        public DateTime IncomeDate { get; set; }

        public string Description { get; set; }
    }
}