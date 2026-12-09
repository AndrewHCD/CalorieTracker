using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.DTOs
{
    // INPUT DTO: what the client sends to log a food
    // If a rule below is broken, the API sends back a 400 error with the message automatically
    public class CreateFoodLogDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid user id is required.")]
        public int UserId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A valid food id is required.")]
        public int FoodId { get; set; }

        // Bite size: 100 = the whole serving, 50 = half of it, 200 = two servings.
        // If the client does not send it, it starts at 100.
        [Range(1, 500, ErrorMessage = "Percentage eaten must be between 1 and 500.")]
        public decimal PercentageConsumed { get; set; } = 100;

        // Optional: when the food was eaten. If the client leaves it out, the service uses the current time
        public DateTime? LoggedAt { get; set; }
    }
}