using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the login form
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}