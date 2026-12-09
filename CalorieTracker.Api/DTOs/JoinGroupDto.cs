using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: what the client sends to join a group
    public class JoinGroupDto
    {
        // The user who wants to join
        [Range(1, int.MaxValue, ErrorMessage = "A valid user id is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Invite code is required.")]
        [StringLength(10, ErrorMessage = "Invite code can't exceed 10 characters.")]
        public string InviteCode { get; set; } = string.Empty;
    }
}