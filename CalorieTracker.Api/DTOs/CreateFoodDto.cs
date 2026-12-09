using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: what the client sends when saving a new food.
    // The nutrition values are for one serving of the food.
    // If a rule below is broken, the API sends back a 400 error with the message automatically.
    // Only the name and the calories are required. Protein, carbs, fats, fiber, sugar and sodium
    // are optional, and they are saved as 0 if the client leaves them out.
    public class CreateFoodDto
    {
        // Which user is saving this food
        [Range(1, int.MaxValue, ErrorMessage = "A valid user id is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Food name is required.")]
        [StringLength(100, ErrorMessage = "Food name can't exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Calories is required.")]
        [Range(0, 10000, ErrorMessage = "Calories must be between 0 and 10,000.")]
        public decimal? Calories { get; set; }

        [Range(0, 1000, ErrorMessage = "Protein must be between 0 and 1,000 grams.")]
        public decimal Protein { get; set; }

        [Range(0, 1000, ErrorMessage = "Carbs must be between 0 and 1,000 grams.")]
        public decimal Carbs { get; set; }

        [Range(0, 1000, ErrorMessage = "Fats must be between 0 and 1,000 grams.")]
        public decimal Fats { get; set; }

        [Range(0, 1000, ErrorMessage = "Fiber must be between 0 and 1,000 grams.")]
        public decimal Fiber { get; set; }

        [Range(0, 1000, ErrorMessage = "Sugar must be between 0 and 1,000 grams.")]
        public decimal Sugar { get; set; }

        [Range(0, 100000, ErrorMessage = "Sodium must be between 0 and 100,000 mg.")]
        public decimal Sodium { get; set; }
    }
}