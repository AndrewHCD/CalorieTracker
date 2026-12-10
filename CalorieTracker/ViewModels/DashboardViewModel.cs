using CalorieTracker.Models;

namespace CalorieTracker.ViewModels
{
    // Everything the dashboard page shows, put together in one object
    public class DashboardViewModel
    {
        // The day being shown
        public DateTime Date { get; set; }

        // The totals for that day
        public DailySummaryDto Summary { get; set; } = new DailySummaryDto();

        // The foods eaten that day
        public List<FoodLogDto> Logs { get; set; } = new List<FoodLogDto>();

        // The past 7 days, newest first
        public List<DailySummaryDto> Week { get; set; } = new List<DailySummaryDto>();

        // The user's current goal (null = no active goal)
        public GoalDto? ActiveGoal { get; set; }
    }
}