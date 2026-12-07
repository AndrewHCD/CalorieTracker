using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Models
{
    // One entry of a user eating a food
    public class FoodLog
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int FoodId { get; set; }
        public Food Food { get; set; } = null!;

        public DateTime LoggedAt { get; set; }

        // Bite size: 100 = the whole food, 50 = half
        [Precision(5, 2)]
        public decimal PercentageConsumed { get; set; } = 100;
    }
}