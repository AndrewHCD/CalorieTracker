namespace CalorieTracker.Models
{
    // A copy of the APIs LoginDto: exactly what we send to api/Users/login on swagger
    public class LoginDto
    {
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}