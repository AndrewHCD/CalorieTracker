using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CalorieTracker.ViewModels
{
    // ViewModel for the "log a food" form
    public class LogFoodViewModel
    {
        // The food chosen in the dropdown (null until the user picks one)
        [Required(ErrorMessage = "Please choose a food.")]
        [Display(Name = "Food")]
        public int? FoodId { get; set; }

        // Bite size: 100 = the whole serving, 50 = half
        [Range(1, 100, ErrorMessage = "Percentage eaten must be between 1 and 100.")]
        [Display(Name = "Percentage eaten")]
        public decimal PercentageConsumed { get; set; } = 100;

        // Optional: leave it empty to log the food as eaten right now
        [Display(Name = "When did you eat it? (optional)")]
        public DateTime? LoggedAt { get; set; }

        // Page-only data: the options for the dropdown (not sent to the API)
        public List<SelectListItem> Foods { get; set; } = new List<SelectListItem>();
    }
}