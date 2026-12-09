namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: api sends back user
    // It does not have the password, so the password info never leaves the server
    // If we sent the User entity directly, the password hash would be sent out too
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DailyCalorieGoal { get; set; }
    }
}