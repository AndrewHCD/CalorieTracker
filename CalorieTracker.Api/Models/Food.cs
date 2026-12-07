using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Models
{
    // A saved food, so the user does not need to re-enter the data
    public class Food
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Calories { get; set; }

        [Precision(10, 2)]
        public decimal Protein { get; set; }

        [Precision(10, 2)]
        public decimal Carbs { get; set; }

        [Precision(10, 2)]
        public decimal Fats { get; set; }

        [Precision(10, 2)]
        public decimal Fiber { get; set; }

        [Precision(10, 2)]
        public decimal Sugar { get; set; }

        [Precision(10, 2)]
        public decimal Sodium { get; set; }

        // The user who saved this food
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<FoodLog> FoodLogs { get; set; } = new List<FoodLog>();
    }
}