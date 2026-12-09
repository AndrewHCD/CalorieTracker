namespace CalorieTracker.Models
{
    // A copy of the APIs UserDto. The property names must match the APIs database,
    // so the client can read the response. It has no password, same as the APIs version.
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DailyCalorieGoal { get; set; }
    }
}