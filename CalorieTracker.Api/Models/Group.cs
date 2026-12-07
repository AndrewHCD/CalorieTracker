using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        // Users need this code to join the group
        [Required]
        [StringLength(10)]
        public string InviteCode { get; set; } = string.Empty;

        // The group leader
        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;

        public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
    }
}