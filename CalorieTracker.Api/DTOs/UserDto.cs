using CalorieTracker.Api.Models;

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

        // The profile. Age is worked out from the birthday, so it is always correct.
        public DateTime? DateOfBirth { get; set; }
        public Sex? Sex { get; set; }
        public int? HeightCm { get; set; }
        public int? Age { get; set; }

        // true once the birthday, sex and height have all been filled in
        public bool IsProfileComplete { get; set; }
    }
}