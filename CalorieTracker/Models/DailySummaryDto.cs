namespace CalorieTracker.Models
{
    // A copy of the APIs DailySummaryDto: the totals for one day everything the user ate and the nutrients 
    public class DailySummaryDto
    {
        public DateTime Date { get; set; }
        public int EntryCount { get; set; }
        public decimal TotalCalories { get; set; }
        public decimal TotalProtein { get; set; }
        public decimal TotalCarbs { get; set; }
        public decimal TotalFats { get; set; }
        public decimal TotalFiber { get; set; }
        public decimal TotalSugar { get; set; }
        public decimal TotalSodium { get; set; }
        public int DailyCalorieGoal { get; set; }
        public decimal CaloriesRemaining { get; set; }
    }
}