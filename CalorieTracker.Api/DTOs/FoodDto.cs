namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: what the API sends back when someone asks for a saved food
    public class FoodDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public decimal Fiber { get; set; }
        public decimal Sugar { get; set; }
        public decimal Sodium { get; set; }

        // Which user saved this food
        public int UserId { get; set; }
    }
}