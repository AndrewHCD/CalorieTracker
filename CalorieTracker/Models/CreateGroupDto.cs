namespace CalorieTracker.Models
{
    // A copy of the APIs CreateGroupDto: exactly what we send to POST api/Groups
    public class CreateGroupDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}