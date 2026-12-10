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

        [Display(Name = "Activity level")]
        public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.ModeratelyActive;

        [Required(ErrorMessage = "Current weight is required.")]
        [Range(80, 700, ErrorMessage = "Current weight must be between 80 and 700 lbs.")]
        [Display(Name = "Current weight (lbs)")]
        public decimal? CurrentWeightLbs { get; set; }

        [Required(ErrorMessage = "Target weight is required.")]
        [Range(80, 700, ErrorMessage = "Target weight must be between 80 and 700 lbs.")]
        [Display(Name = "Target weight (lbs)")]
        public decimal? TargetWeightLbs { get; set; }

        [Required(ErrorMessage = "Weeks to reach the goal is required.")]
        [Range(1, 104, ErrorMessage = "Weeks must be between 1 and 104.")]
        [Display(Name = "Weeks to reach it")]
        public int? WeeksToReach { get; set; }

        // Page-only data: filled in when the user clicks Calculate, so the page can show the plan
        public GoalPlanDto? Plan { get; set; }
    }
}