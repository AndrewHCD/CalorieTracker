using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Models
{
    public class Goal
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public GoalType Type { get; set; }

        [Precision(6, 2)]
        public decimal StartWeightLbs { get; set; }

        [Precision(6, 2)]
        public decimal TargetWeightLbs { get; set; }

        public int WeeksToReach { get; set; }

        public int TargetCalories { get; set; }

        public int TargetProtein { get; set; }

        public DateTime StartDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}