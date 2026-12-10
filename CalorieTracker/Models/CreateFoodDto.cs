namespace CalorieTracker.Models
{
    // A copy of the APIs CreateFoodDto: exactly what we send to POST api/Foods
    public class CreateFoodDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public decimal Fiber { get; set; }
        public decimal Sugar { get; set; }
        public decimal Sodium { get; set; }
    }
}