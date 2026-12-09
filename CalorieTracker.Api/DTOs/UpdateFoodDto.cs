using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO for editing a saved food.
    // It is the same as CreateFoodDto but without UserId, because once a food is saved
    // it always belongs to the same user
    // Only the name and the calories are required. The other nutrient fields are optional (saved as 0 if left out).
    public class UpdateFoodDto
    {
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