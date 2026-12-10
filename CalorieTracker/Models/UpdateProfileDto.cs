namespace CalorieTracker.Models
{
    // A copy of the APIs UpdateProfileDto: exactly what we send to PUT api/Users/{id}/profile
    public class UpdateProfileDto
    {
        public DateTime? DateOfBirth { get; set; }
        public string Sex { get; set; } = string.Empty;
        public int? HeightCm { get; set; }
    }
}