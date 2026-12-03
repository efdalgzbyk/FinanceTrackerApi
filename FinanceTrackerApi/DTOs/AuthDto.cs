using System.ComponentModel.DataAnnotations;

namespace FinanceTrackerApi.DTOs
{
    public class AuthDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
