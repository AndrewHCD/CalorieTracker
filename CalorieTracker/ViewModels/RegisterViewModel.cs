using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.ViewModels
{
    // A ViewModel shapes the data for one page ( this is the register form)
    // It has a field the API doesn't need (ConfirmPassword), which is only used to check
    // that the user typed the same password twice
    // These rules give instant feedback in the browser. The API checks everything again,
    // because client side validation is for convenience and server side is for safety
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can't exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 100 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare("Password", ErrorMessage = "The passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Range(500, 10000, ErrorMessage = "Daily calorie goal must be between 500 and 10,000.")]
        [Display(Name = "Daily calorie goal")]
        public int DailyCalorieGoal { get; set; } = 2000;
    }
}