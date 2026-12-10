using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the join group form
    public class JoinGroupViewModel
    {
        [Required(ErrorMessage = "Invite code is required.")]
        [StringLength(10, ErrorMessage = "Invite code can't exceed 10 characters.")]
        [Display(Name = "Invite code")]
        public string InviteCode { get; set; } = string.Empty;
    }
}