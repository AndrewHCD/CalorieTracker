using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: what the client sends to create a group.
    // The invite code is not here, because the server makes it
    public class CreateGroupDto
    {
        // The user creating the group (they become the owner)
        [Range(1, int.MaxValue, ErrorMessage = "A valid user id is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Group name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Group name must be between 3 and 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}