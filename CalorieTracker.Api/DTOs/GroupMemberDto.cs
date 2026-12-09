namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: one member of a group
    public class GroupMemberDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;

        // true = this member is the group owner (leader)
        public bool IsOwner { get; set; }

        public DateTime JoinedAt { get; set; }
    }
}