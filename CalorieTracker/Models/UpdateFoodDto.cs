namespace CalorieTracker.Models
{
    // A copy of the APIs UpdateFoodDto: exactly what we send to PUT api/Foods/{id} (without a UserId)
    public class UpdateFoodDto
    {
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