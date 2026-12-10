using CalorieTracker.Models;

namespace CalorieTracker.ViewModels
{
    // Everything the goals page shows: the current goal and the history
    public class GoalsViewModel
    {
        // null = the user has no active goal
        public GoalDto? Active { get; set; }

        public List<GoalDto> History { get; set; } = new List<GoalDto>();
    }
}