using CalorieTracker.Models;

namespace CalorieTracker.ViewModels
{
    // Everything the group page shows, put together in one object
    public class GroupDetailsViewModel
    {
        public GroupDto Group { get; set; } = new GroupDto();

        // The day being shown
        public DateTime Date { get; set; }

        // Every member with their totals and foods for that day
        public List<MemberIntakeDto> Members { get; set; } = new List<MemberIntakeDto>();

        // The logged-in user, and whether they own this group (decides which buttons to show)
        public int CurrentUserId { get; set; }
        public bool IsOwner { get; set; }
    }
}