namespace CalorieTracker.Models
{
    // A copy of the APIs FoodLogDto: one logged meal
    // The nutrition numbers are what the user actually ate (the percentage is already applied)
    // example eat 50 percent of ur food and u get 50 percent of the nutrienents 
    public class FoodLogDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public DateTime LoggedAt { get; set; }
        public decimal PercentageConsumed { get; set; }
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public decimal Fiber { get; set; }
        public decimal Sugar { get; set; }
        public decimal Sodium { get; set; }
    }
}