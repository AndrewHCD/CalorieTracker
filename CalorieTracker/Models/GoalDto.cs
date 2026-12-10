namespace CalorieTracker.Models
{
    // A copy of the APIs GoalDto: a saved goal
    // the goal the userr sets and who its owned by, and additonal information what they want to reach and the targets
    public class GoalDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal StartWeightLbs { get; set; }
        public decimal TargetWeightLbs { get; set; }
        public int WeeksToReach { get; set; }
        public int TargetCalories { get; set; }
        public int TargetProtein { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}