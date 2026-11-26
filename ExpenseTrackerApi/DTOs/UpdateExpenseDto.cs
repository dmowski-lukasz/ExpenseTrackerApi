using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerApi.DTOs
{
    public class UpdateExpenseDto
    {
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int CategoryId { get; set; }
    }
}

