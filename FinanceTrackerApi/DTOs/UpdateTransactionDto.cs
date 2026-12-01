using System.ComponentModel.DataAnnotations;

namespace FinanceTrackerApi.DTOs
    {
        public class UpdateTransactionDto
        {
            [Required(ErrorMessage ="Title is not empty")]
            [StringLength(100,MinimumLength =2,ErrorMessage = "Title must be between 2 and 100 characters")]
            public string title { get; set; } = string.Empty;
            [Range(0.01,double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
            public decimal amount { get; set; } = 0;
            [Required]
            [RegularExpression("Income|Expense", ErrorMessage = "Type must be either 'Income' or 'Expense'")]
            public string type { get; set; } = string.Empty;
            [Required]
            public DateTime date { get; set; } = DateTime.Now;
            public int? categoryId { get; set; } //Eski kayitlarla cakismamamak icin nullable yaptik "?"
        }
    }
