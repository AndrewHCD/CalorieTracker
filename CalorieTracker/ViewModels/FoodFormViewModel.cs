using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the add food and edit food forms
    // Only the name and the calories are required. The other numbers use "decimal?" 
    // (a number that is allowed to be empty), so the user can leave them blank since people wont always know like fiber
    // and the controller saves them as 0
    public class FoodFormViewModel
    {
        // Used by Edit (0 when adding a new food)
        public int Id { get; set; }

        [Required(ErrorMessage = "Food name is required.")]
        [StringLength(100, ErrorMessage = "Food name can't exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Calories is required.")]
        [Range(0, 10000, ErrorMessage = "Calories must be between 0 and 10,000.")]
        public decimal? Calories { get; set; }

        [Range(0, 1000, ErrorMessage = "Protein must be between 0 and 1,000 grams.")]
        [Display(Name = "Protein (g)")]
        public decimal? Protein { get; set; }

        [Range(0, 1000, ErrorMessage = "Carbs must be between 0 and 1,000 grams.")]
        [Display(Name = "Carbs (g)")]
        public decimal? Carbs { get; set; }

        [Range(0, 1000, ErrorMessage = "Fats must be between 0 and 1,000 grams.")]
        [Display(Name = "Fats (g)")]
        public decimal? Fats { get; set; }

        [Range(0, 1000, ErrorMessage = "Fiber must be between 0 and 1,000 grams.")]
        [Display(Name = "Fiber (g)")]
        public decimal? Fiber { get; set; }

        [Range(0, 1000, ErrorMessage = "Sugar must be between 0 and 1,000 grams.")]
        [Display(Name = "Sugar (g)")]
        public decimal? Sugar { get; set; }

        [Range(0, 100000, ErrorMessage = "Sodium must be between 0 and 100,000 mg.")]
        [Display(Name = "Sodium (mg)")]
        public decimal? Sodium { get; set; }
    }
}