namespace CalorieTracker.Api.Models
{
    // Join table: a user can be in many groups, a group has many users
    public class GroupMember
    {
        public int Id { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime JoinedAt { get; set; }

        // true = this is the group the user picked as their primary group
        public bool IsPrimary { get; set; }
    }
}