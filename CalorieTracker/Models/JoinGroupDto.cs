namespace CalorieTracker.Models
{
    // A copy of the APIs JoinGroupDto: exactly what we send to POST api/Groups/join
    public class JoinGroupDto
    {
        public int UserId { get; set; }
        public string InviteCode { get; set; } = string.Empty;
    }
}