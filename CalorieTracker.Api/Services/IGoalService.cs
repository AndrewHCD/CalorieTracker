using CalorieTracker.Api.DTOs;

namespace CalorieTracker.Api.Services
{
    // The list of what the goal service can do (the controller only knows about this list)
    // The service never returns HTTP results like NotFound(). It returns data, null, or true/false,
    // and the controller decides the status code
    public interface IGoalService
    {
        GoalPlanDto Calculate(CreateGoalDto dto);          // throws an error if a rule fails
        Task<GoalDto> CreateAsync(CreateGoalDto dto);      // throws an error if a rule fails
        Task<GoalDto?> GetByIdAsync(int id);               // null = goal not found
        Task<GoalDto?> GetActiveByUserAsync(int userId);   // null = no active goal (or no such user)
        Task<List<GoalDto>?> GetByUserAsync(int userId);   // null = user not found
        Task<bool> DeleteAsync(int id);                    // false = goal not found
    }
}