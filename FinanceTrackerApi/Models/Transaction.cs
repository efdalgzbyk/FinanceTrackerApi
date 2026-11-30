namespace FinanceTrackerApi.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public Transaction()
        {
        }

        public Transaction(int id, string title, decimal amount, string type, DateTime date)
        {
            Id = id;
            Title = title;
            Amount = amount;
            Type = type;
            Date = date;
        }

    }
}