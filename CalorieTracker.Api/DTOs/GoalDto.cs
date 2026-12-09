using CalorieTracker.Api.Models;

namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: a saved goal, as the API sends it back
    public class GoalDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GoalType Type { get; set; }
        public decimal StartWeightLbs { get; set; }
        public decimal TargetWeightLbs { get; set; }
        public int WeeksToReach { get; set; }
        public int TargetCalories { get; set; }
        public int TargetProtein { get; set; }
        public DateTime StartDate { get; set; }

        // Worked out from the start date and the weeks (not stored in the database)
        public DateTime EndDate { get; set; }

        // true = this is the user's current goal
        public bool IsActive { get; set; }
    }
}