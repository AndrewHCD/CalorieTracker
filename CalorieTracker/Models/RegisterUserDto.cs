namespace CalorieTracker.Models
{
    // A copy of the APIs RegisterUserDto: exactly what we send to api/Users/register on swagger
    // The validation rules live on the API and in the ViewModel, so there are none here
    public class RegisterUserDto
    {
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int DailyCalorieGoal { get; set; }
    }
}