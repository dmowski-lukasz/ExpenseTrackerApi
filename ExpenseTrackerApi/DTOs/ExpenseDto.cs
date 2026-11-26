namespace ExpenseTrackerApi.DTOs
{
    public class ExpenseDto
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
    }
}
