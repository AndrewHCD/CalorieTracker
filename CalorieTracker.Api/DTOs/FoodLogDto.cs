namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: one logged meal, as the API sends it back
    // The nutrition numbers here are what the user actually ate, not the full serving
    // Example: if a food has 400 calories and the user ate 50%, Calories here is 200
    public class FoodLogDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }

        // Flat field (just the name) so we don't send the whole Food object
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