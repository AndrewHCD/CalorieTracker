namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: the totals for one day.
    // None of these numbers are stored in the database. They are worked out
    // from the food logs when someone logs 
    public class DailySummaryDto
    {
        public DateTime Date { get; set; }

        // How many foods were logged that day
        public int EntryCount { get; set; }

        public decimal TotalCalories { get; set; }
        public decimal TotalProtein { get; set; }
        public decimal TotalCarbs { get; set; }
        public decimal TotalFats { get; set; }
        public decimal TotalFiber { get; set; }
        public decimal TotalSugar { get; set; }
        public decimal TotalSodium { get; set; }

        // The user's daily calorie goal, and how much of it is left (negative = went over)
        public int DailyCalorieGoal { get; set; }
        public decimal CaloriesRemaining { get; set; }
    }
}