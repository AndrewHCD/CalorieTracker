using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public int DailyCalorieGoal { get; set; }

        public ICollection<Food> Foods { get; set; } = new List<Food>();
        public ICollection<FoodLog> FoodLogs { get; set; } = new List<FoodLog>();
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    }
}