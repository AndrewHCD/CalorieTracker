namespace CalorieTracker.Models
{
    // A copy of the APIs MemberDashboardDto: everything the dashboard shows for another group member
    // GoalType is text (like "Deficit"), because the API sends enums as words
    public class MemberDashboardDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DailySummaryDto Summary { get; set; } = new DailySummaryDto();
        public List<FoodLogDto> Logs { get; set; } = new List<FoodLogDto>();
        public List<DailySummaryDto> Week { get; set; } = new List<DailySummaryDto>();
        public string? GoalType { get; set; }
        public int? TargetProtein { get; set; }
    }
}