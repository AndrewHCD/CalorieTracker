namespace CalorieTracker.Models
{
    // A copy of the APIs CreateFoodLogDto: exactly what we send to POST api/FoodLogs
    public class CreateFoodLogDto
    {
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public decimal PercentageConsumed { get; set; }

        // null = "now" (the API fills it in)
        public DateTime? LoggedAt { get; set; }
    }
}