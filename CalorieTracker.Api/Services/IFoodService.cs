using CalorieTracker.Api.DTOs;

namespace CalorieTracker.Api.Services
{
    // The list of what the food service can do (the controller only knows about this list)
    // The service never returns HTTP results like NotFound(). It returns data, null, or true/false,
    // and the controller decides the status code
    public interface IFoodService
    {
        Task<List<FoodDto>?> GetByUserAsync(int userId);       // null = that user does not exist
        Task<FoodDto?> GetByIdAsync(int id);                   // null = food not found
        Task<FoodDto> CreateAsync(CreateFoodDto dto);          // throws an error if a rule fails
        Task<bool> UpdateAsync(int id, UpdateFoodDto dto);     // false = food not found
        Task<bool> DeleteAsync(int id);                        // false = food not found
    }
}