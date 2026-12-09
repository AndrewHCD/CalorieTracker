using CalorieTracker.Api.Models;

namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: the result of the calculator. Nothing here is saved to the database
    public class GoalPlanDto
    {
        public GoalType Type { get; set; }

        // Calories the user burns in a day to stay at the same weight
        public int MaintenanceCalories { get; set; }

        // How many lbs per week the user will lose (negative) or gain (positive)
        public decimal WeeklyChangeLbs { get; set; }

        // How many calories per day to take away (negative) or add (positive) to maintenance
        public int DailyCalorieChange { get; set; }

        public int TargetCalories { get; set; }
        public int TargetProtein { get; set; }

        public DateTime EstimatedEndDate { get; set; }
    }
}