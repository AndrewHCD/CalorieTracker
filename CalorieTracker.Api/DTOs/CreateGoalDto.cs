using System.ComponentModel.DataAnnotations;
using CalorieTracker.Api.Models;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: used by both the calculator and the save endpoint
    // The age, height, sex and activity level are only used to do the math
    // They are not saved, only the results are
    // If a rule below is broken, the API sends back a 400 error with the message automatically
    public class CreateGoalDto
    {
        // Only needed when saving a goal (the calculator ignores it)
        public int UserId { get; set; }

        // Deficit (lose weight), Bulk (gain weight) or Maintenance (stay the same)
        public GoalType Type { get; set; }

        public Sex Sex { get; set; }

        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        [Range(120, 230, ErrorMessage = "Height must be between 120 and 230 cm.")]
        public int HeightCm { get; set; }

        public ActivityLevel ActivityLevel { get; set; }

        [Range(80, 700, ErrorMessage = "Current weight must be between 80 and 700 lbs.")]
        public decimal CurrentWeightLbs { get; set; }

        // For a Maintenance goal this is ignored
        [Range(80, 700, ErrorMessage = "Target weight must be between 80 and 700 lbs.")]
        public decimal TargetWeightLbs { get; set; }

        // How many weeks the user wants to take to reach the target weight
        // For a Maintenance goal this is ignored (use 0)
        [Range(0, 104, ErrorMessage = "Weeks must be between 0 and 104.")]
        public int WeeksToReach { get; set; }
    }
}