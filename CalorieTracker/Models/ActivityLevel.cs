using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models
{
    // Only used to build the dropdown on the goal form (the names match the APIs ActivityLevel enum)
    public enum ActivityLevel
    {
        [Display(Name = "Sedentary (little or no exercise)")]
        Sedentary = 0,

        [Display(Name = "Lightly active (exercise 1 to 3 days a week)")]
        LightlyActive = 1,

        [Display(Name = "Moderately active (exercise 3 to 5 days a week)")]
        ModeratelyActive = 2,

        [Display(Name = "Very active (exercise 6 to 7 days a week)")]
        VeryActive = 3,

        [Display(Name = "Extremely active (hard exercise every day or a physical job)")]
        ExtremelyActive = 4
    }
}