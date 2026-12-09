using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Services
{
    // Business rules for food logs, and the daily calorie and nutrient calculation:
    // each logged foods numbers are multiplied by the percentage eaten, then added up per day
    public class FoodLogService : IFoodLogService
    {
        private readonly AppDbContext _context;

        public FoodLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FoodLogDto> CreateAsync(CreateFoodLogDto dto)
        {
            // Business rule: the user must exist.
            // ArgumentException is turned into a 400 Bad Request by the controller.
            bool userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
            {
                throw new ArgumentException("User does not exist.");
            }

            // Business rule: the food must exist
            var food = await _context.Foods.FindAsync(dto.FoodId);
            if (food == null)
            {
                throw new ArgumentException("Food does not exist.");
            }

            // Business rule: you can only log your own saved foods
            if (food.UserId != dto.UserId)
            {
                throw new ArgumentException("That food does not belong to this user.");
            }

            // If the client did not say when the food was eaten, use the current time
            DateTime loggedAt = dto.LoggedAt ?? DateTime.Now;
            
            // this computer's local time before comparing, or "now" would look like the future
            if (loggedAt.Kind == DateTimeKind.Utc)
            {
                loggedAt = loggedAt.ToLocalTime();
            }

            // Business rule: you cant log food that has not been eaten yet
            if (loggedAt > DateTime.Now)
            {
                throw new ArgumentException("You can't log food in the future.");
            }

            // Turn the input DTO into a FoodLog entity (the database version)
            var log = new FoodLog
            {
                UserId = dto.UserId,
                FoodId = dto.FoodId,
                Food = food,
                LoggedAt = loggedAt,
                PercentageConsumed = dto.PercentageConsumed
            };

            _context.FoodLogs.Add(log);
            await _context.SaveChangesAsync();

            return MapToDto(log);
        }

        public async Task<FoodLogDto?> GetByIdAsync(int id)
        {
            // Include() also loads the Food, because we need its name and numbers
            var log = await _context.FoodLogs
                .Include(fl => fl.Food)
                .FirstOrDefaultAsync(fl => fl.Id == id);

            if (log == null)
            {
                return null;
            }

            return MapToDto(log);
        }

        public async Task<List<FoodLogDto>?> GetByDateAsync(int userId, DateTime date)
        {
            bool userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return null;
            }

            // A day runs from midnight up to (but not including) the next midnight
            DateTime start = date.Date;
            DateTime end = start.AddDays(1);

            return await GetLogDtosAsync(userId, start, end);
        }

        public async Task<DailySummaryDto?> GetDailySummaryAsync(int userId, DateTime date)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return null;
            }

            DateTime start = date.Date;
            DateTime end = start.AddDays(1);

            var logs = await GetLogDtosAsync(userId, start, end);

            return BuildSummary(start, logs, user.DailyCalorieGoal);
        }

        public async Task<List<DailySummaryDto>?> GetWeekAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return null;
            }

            // The past week = today and the 6 days before it
            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-6);

            // One database query for the whole week, then we split it up by day
            var logs = await GetLogDtosAsync(userId, weekStart, today.AddDays(1));

            var summaries = new List<DailySummaryDto>();
            for (int i = 0; i < 7; i++)
            {
                DateTime day = today.AddDays(-i); // newest day first
                var dayLogs = logs.Where(l => l.LoggedAt.Date == day).ToList();
                summaries.Add(BuildSummary(day, dayLogs, user.DailyCalorieGoal));
            }

            return summaries;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var log = await _context.FoodLogs.FindAsync(id);
            if (log == null)
            {
                return false;
            }

            _context.FoodLogs.Remove(log);
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper: gets a users logs between two times and turns them into DTOs
        private async Task<List<FoodLogDto>> GetLogDtosAsync(int userId, DateTime start, DateTime end)
        {
            var logs = await _context.FoodLogs
                .Include(fl => fl.Food)
                .Where(fl => fl.UserId == userId && fl.LoggedAt >= start && fl.LoggedAt < end)
                .OrderBy(fl => fl.LoggedAt)
                .ToListAsync();

            return logs.Select(MapToDto).ToList();
        }

        // Helper: adds up one days logs into a summary
        // The logs here already have the percentage applied, so we only need to add them
        private static DailySummaryDto BuildSummary(DateTime day, List<FoodLogDto> logs, int dailyCalorieGoal)
        {
            decimal totalCalories = logs.Sum(l => l.Calories);

            return new DailySummaryDto
            {
                Date = day.Date,
                EntryCount = logs.Count,
                TotalCalories = totalCalories,
                TotalProtein = logs.Sum(l => l.Protein),
                TotalCarbs = logs.Sum(l => l.Carbs),
                TotalFats = logs.Sum(l => l.Fats),
                TotalFiber = logs.Sum(l => l.Fiber),
                TotalSugar = logs.Sum(l => l.Sugar),
                TotalSodium = logs.Sum(l => l.Sodium),
                DailyCalorieGoal = dailyCalorieGoal,
                CaloriesRemaining = dailyCalorieGoal - totalCalories
            };
        }

        // Turns a FoodLog (database version) into a FoodLogDto (the version we send out)
        // This is where the percentage is applied: 50 percent becomes a factor of 0.5
        // and every nutrient of the food is multiplied by it The food must be loaded already.
        private static FoodLogDto MapToDto(FoodLog log)
        {
            decimal factor = log.PercentageConsumed / 100m;

            return new FoodLogDto
            {
                Id = log.Id,
                UserId = log.UserId,
                FoodId = log.FoodId,
                FoodName = log.Food.Name,
                LoggedAt = log.LoggedAt,
                PercentageConsumed = log.PercentageConsumed,
                Calories = Math.Round(log.Food.Calories * factor, 2),
                Protein = Math.Round(log.Food.Protein * factor, 2),
                Carbs = Math.Round(log.Food.Carbs * factor, 2),
                Fats = Math.Round(log.Food.Fats * factor, 2),
                Fiber = Math.Round(log.Food.Fiber * factor, 2),
                Sugar = Math.Round(log.Food.Sugar * factor, 2),
                Sodium = Math.Round(log.Food.Sodium * factor, 2)
            };
        }
    }
}