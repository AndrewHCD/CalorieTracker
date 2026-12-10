namespace CalorieTracker.Models
{
    // A copy of the APIs CreateGoalDto: exactly what we send to the calculator and the save endpoint
    // Type, Sex and ActivityLevel are strings holding the enum name (like "Deficit")
    public class CreateGoalDto
    {
        public int UserId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
        public int Age { get; set; }
        public int HeightCm { get; set; }
        public string ActivityLevel { get; set; } = string.Empty;
        public decimal CurrentWeightLbs { get; set; }
        public decimal TargetWeightLbs { get; set; }
        public int WeeksToReach { get; set; }
    }
}