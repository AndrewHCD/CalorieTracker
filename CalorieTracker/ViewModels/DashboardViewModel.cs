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

        // Whose dashboard this is (the name shown next to the word Dashboard)
        public string DashboardName { get; set; } = string.Empty;

        // true when looking at another group member's dashboard: no logging, no deleting, no goal setting
        public bool IsReadOnly { get; set; }

        // The logged-in user, and when looking at someone else, the group and the member being viewed
        public int CurrentUserId { get; set; }
        public int? GroupId { get; set; }
        public int? MemberUserId { get; set; }

        // The names in the dropdown next to the dashboard title (the members of the primary group)
        public List<GroupMemberDto> GroupMembers { get; set; } = new List<GroupMemberDto>();
    }
}