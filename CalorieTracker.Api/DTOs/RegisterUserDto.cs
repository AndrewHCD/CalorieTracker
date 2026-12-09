using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: client sends when someone registers
    // It only has the fields we allow the client to fill in. If the client sends extra
    // things (like an Id), they are ignored, so nobody can just put in data they shouldn't
    // If one is broken, the API sends back a 400 error with the message, before our code even runs.
    public class RegisterUserDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can't exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        // password
        // It only lives here The service turns it into a hash before saving anything
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 20 characters.")]
        public string Password { get; set; } = string.Empty;

        // If the client does not send a calorie goal, it starts at 2000 as a default
        [Range(500, 10000, ErrorMessage = "Daily calorie goal must be between 500 and 10,000.")]
        public int DailyCalorieGoal { get; set; } = 2000;
    }
}