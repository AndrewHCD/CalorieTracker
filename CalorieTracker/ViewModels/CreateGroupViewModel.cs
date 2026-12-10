using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the create group form
    public class CreateGroupViewModel
    {
        [Required(ErrorMessage = "Group name is required.")]
        [StringLength(25, MinimumLength = 3, ErrorMessage = "Group name must be between 3 and 25 characters.")]
        [Display(Name = "Group name")]
        public string Name { get; set; } = string.Empty;
    }
}