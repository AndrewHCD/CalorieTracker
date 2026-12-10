using System.ComponentModel.DataAnnotations;
using CalorieTracker.Models;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the goal calculator form/page
    // The numbers use a type that is allowed to be empty (like "int?") so the form knows what has been left as a blank
   
    public class GoalFormViewModel
    {
        [Display(Name = "Goal type")]
        public GoalType Type { get; set; } = GoalType.Deficit;

        public Sex Sex { get; set; } = Sex.Male;

        [Required(ErrorMessage = "Age is required.")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [Range(120, 230, ErrorMessage = "Height must be between 120 and 230 cm.")]
        [Display(Name = "Height (cm)")]
        public int? HeightCm { get; set; }

        [Display(Name = "Activity level")]
        public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.ModeratelyActive;

        [Required(ErrorMessage = "Current weight is required.")]
        [Range(80, 700, ErrorMessage = "Current weight must be between 80 and 700 lbs.")]
        [Display(Name = "Current weight (lbs)")]
        public decimal? CurrentWeightLbs { get; set; }

        [Range(80, 700, ErrorMessage = "Target weight must be between 80 and 700 lbs.")]
        [Display(Name = "Target weight (lbs)")]
        public decimal? TargetWeightLbs { get; set; }

        [Range(0, 104, ErrorMessage = "Weeks must be between 0 and 104.")]
        [Display(Name = "Weeks to reach it")]
        public int? WeeksToReach { get; set; }

        // Page-only data: filled in when the user clicks Calculate, so the page can show the plan
        public GoalPlanDto? Plan { get; set; }
    }
}