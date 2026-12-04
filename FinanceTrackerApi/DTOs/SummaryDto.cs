namespace FinanceTrackerApi.DTOs
{
    public class SummaryDto
    {
        //Endpointin donecegi veri yapisini burada tanimliyoruz...
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance { get; set; }
        public int TransactionCount { get; set; }
    }
}
