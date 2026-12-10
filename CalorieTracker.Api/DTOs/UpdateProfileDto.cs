using System.ComponentModel.DataAnnotations;
using CalorieTracker.Api.Models;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: what the client sends to save the profile page
    public class UpdateProfileDto
    {
        // "DateTime?" means the value is allowed to be missing, which is how [Required] can notice it is
        [Required(ErrorMessage = "Birthday is required.")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Sex is required.")]
        public Sex? Sex { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [Range(100, 250, ErrorMessage = "Height must be between 100 and 250 cm.")]
        public int? HeightCm { get; set; }
    }
}