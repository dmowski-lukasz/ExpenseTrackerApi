using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerApi.DTOs
{
    public class CreateCategoryDto
    {
        [Required]
        [MaxLength(30)]
        public string Name { get; set; } = string.Empty;
    }
}

