namespace CalorieTracker.Models
{
    // A copy of the APIs GoalPlanDto: the result of the calculator (nothing is saved)
    // helps calcualte the result for to work towards the goal
    public class GoalPlanDto
    {
        public string Type { get; set; } = string.Empty;
        public int MaintenanceCalories { get; set; }
        public decimal WeeklyChangeLbs { get; set; }
        public int DailyCalorieChange { get; set; }
        public int TargetCalories { get; set; }
        public int TargetProtein { get; set; }
        public DateTime EstimatedEndDate { get; set; }
    }
}