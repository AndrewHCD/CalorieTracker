using CalorieTracker.Api.Models;

namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: everything the dashboard shows for one group member.
    // It only has the goal type and the protein target, not the member's weights,
    // because the other members have no need to see those.
    public class MemberDashboardDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;

        // The totals for the chosen day, the foods eaten that day, and the past week
        public DailySummaryDto Summary { get; set; } = new DailySummaryDto();
        public List<FoodLogDto> Logs { get; set; } = new List<FoodLogDto>();
        public List<DailySummaryDto> Week { get; set; } = new List<DailySummaryDto>();

        // null = the member has no active goal (so they are on Maintenance)
        public GoalType? GoalType { get; set; }
        public int? TargetProtein { get; set; }
    }
}