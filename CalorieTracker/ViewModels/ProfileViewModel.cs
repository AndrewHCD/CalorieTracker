using System.ComponentModel.DataAnnotations;
using CalorieTracker.Models;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the profile page
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Birthday is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Birthday")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please choose an option.")]
        public Sex? Sex { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [Range(100, 250, ErrorMessage = "Height must be between 100 and 250 cm.")]
        [Display(Name = "Height (cm)")]
        public int? HeightCm { get; set; }

        // Page-only: worked out by the API from the birthday. It is only shown, never sent back
        public int? Age { get; set; }
    }
}