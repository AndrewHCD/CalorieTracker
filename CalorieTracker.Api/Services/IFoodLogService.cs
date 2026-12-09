using CalorieTracker.Api.DTOs;

namespace CalorieTracker.Api.Services
{
    // The list of what the food log service can do (the controller only knows about this list)
    // The service never returns HTTP results like NotFound(). It returns data, null, or true/false
    // and the controller decides the status code
    public interface IFoodLogService
    {
        Task<FoodLogDto> CreateAsync(CreateFoodLogDto dto);                   // throws an error if a rule fails
        Task<FoodLogDto?> GetByIdAsync(int id);                               // null = log not found
        Task<List<FoodLogDto>?> GetByDateAsync(int userId, DateTime date);    // null = user not found
        Task<DailySummaryDto?> GetDailySummaryAsync(int userId, DateTime date); // null = user not found
        Task<List<DailySummaryDto>?> GetWeekAsync(int userId);                // null = user not found
        Task<bool> DeleteAsync(int id);                                       // false = log not found
    }
}