namespace CalorieTracker.Models
{
    // A copy of the APIs GroupMemberDto: one member of a group (used for the dashboard dropdown)
    public class GroupMemberDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsOwner { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}