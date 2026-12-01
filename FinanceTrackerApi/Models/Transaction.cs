namespace FinanceTrackerApi.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int? CategoryId { get; set; } //Eski kayitlarla cakismamamak icin nullable yaptik "?"
        public Category? Category { get; set; } //Eski kayitlarla cakismamamak icin nullable yaptik "?"

        public Transaction()
        {
        }

        public Transaction(int id, string title, decimal amount, string type, DateTime date, int? categoryId, Category? category)
        {
            Id = id;
            Title = title;
            Amount = amount;
            Type = type;
            Date = date;
            CategoryId = categoryId;
            Category = category;
        }

    }
}