using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models
{
    // Only used to build the dropdown on the goal form
    // The names must match the APIs GoalType names exactly, because we send the name as text
    // [Display] is the text the dropdown shows
    // since enums cannot be sent thats why its sent as a plain text
    public enum GoalType
    {
        [Display(Name = "Deficit (lose weight)")]
        Deficit = 0,

        [Display(Name = "Bulk (gain weight)")]
        Bulk = 1,

        [Display(Name = "Maintenance (stay the same)")]
        Maintenance = 2
    }
}