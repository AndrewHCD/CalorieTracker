using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Services
{
    // Business rules for goals, and the deficit / bulk / maintenance calculation
    // The numbers used here are common rules of thumb, not medical advice
    public class GoalService : IGoalService
    {
        // One pound of body weight is about 3500 calories
        private const decimal CaloriesPerPound = 3500m;

        // Safe speed limits for changing weight
        private const decimal MaxLossPerWeek = 2m;   // lbs
        private const decimal MaxGainPerWeek = 1m;   // lbs

        // Lowest calories per day we allow
        private const int MinCaloriesMale = 1500;
        private const int MinCaloriesFemale = 1200;

        // A BMI under 18.5 is considered underweight
        private const decimal MinHealthyBmi = 18.5m;

        private const decimal LbsToKg = 0.45359237m; // 1 pound = 0.45359237 kilograms

        private readonly AppDbContext _context;

        public GoalService(AppDbContext context)
        {
            _context = context;
        }

        // The calculator. It does not touch the database, it only does math and checks the rules
        public GoalPlanDto Calculate(CreateGoalDto dto)
        {
            decimal weightChange = 0;   // total lbs to change (negative = lose)
            decimal weeklyChange = 0;   // lbs per week (negative = lose)
            int weeks = 0;

            // Rule: the target weight must go the right way for the goal type
            if (dto.Type == GoalType.Deficit && dto.TargetWeightLbs >= dto.CurrentWeightLbs)
            {
                throw new ArgumentException("For a deficit goal, the target weight must be lower than the current weight.");
            }

            if (dto.Type == GoalType.Bulk && dto.TargetWeightLbs <= dto.CurrentWeightLbs)
            {
                throw new ArgumentException("For a bulk goal, the target weight must be higher than the current weight.");
            }

            // A Maintenance goal has no target weight and no time period, so this only applies to the others
            if (dto.Type != GoalType.Maintenance)
            {
                if (dto.WeeksToReach < 1)
                {
                    throw new ArgumentException("Weeks to reach the goal must be at least 1.");
                }

                weeks = dto.WeeksToReach;
                weightChange = dto.TargetWeightLbs - dto.CurrentWeightLbs;
                weeklyChange = weightChange / weeks; // lbs per week = (target weight - current weight) / weeks (negative = losing)
            }

            // Safety rules for losing weight
            if (dto.Type == GoalType.Deficit)
            {
                // Rule: the target weight can't be underweight
                // BMI = weight in kg divided by height in metres, squared
                decimal targetKg = dto.TargetWeightLbs * LbsToKg;
                decimal heightMetres = dto.HeightCm / 100m;
                decimal targetBmi = targetKg / (heightMetres * heightMetres);
                if (targetBmi < MinHealthyBmi)
                {
                    throw new ArgumentException("That target weight is below a healthy BMI (18.5). Choose a higher target weight.");
                }

                // Rule: don't lose weight faster than the safe limit
                if (weeklyChange < -MaxLossPerWeek)
                {
                    int minWeeks = (int)Math.Ceiling(Math.Abs(weightChange) / MaxLossPerWeek);
                    throw new ArgumentException($"That is too fast to lose weight safely (the limit is {MaxLossPerWeek} lbs per week). You would need at least {minWeeks} weeks.");
                }
            }

            // Rule: don't gain weight faster than the safe limit
            if (dto.Type == GoalType.Bulk && weeklyChange > MaxGainPerWeek)
            {
                int minWeeks = (int)Math.Ceiling(weightChange / MaxGainPerWeek);
                throw new ArgumentException($"That is too fast to gain weight safely (the limit is {MaxGainPerWeek} lb per week). You would need at least {minWeeks} weeks.");
            }

            // Step 1: resting calories (BMR) using the Mifflin-St Jeor equation: BMR = (10 x kg) + (6.25 x cm) - (5 x age) + 5 for men, or - 161 for women.
            // It uses weight in kg and height in cm. Men get +5 and women get -161
            decimal weightKg = dto.CurrentWeightLbs * LbsToKg;
            decimal sexAdjustment = dto.Sex == Sex.Male ? 5m : -161m;
            decimal bmr = (10m * weightKg) + (6.25m * dto.HeightCm) - (5m * dto.Age) + sexAdjustment;

            // Step 2: maintenance calories = BMR x activity number (sedentary 1.2, lightly active 1.375, moderately active 1.55, very active 1.725, extremely active 1.9)
            decimal multiplier = dto.ActivityLevel switch
            {
                ActivityLevel.Sedentary => 1.2m,
                ActivityLevel.LightlyActive => 1.375m,
                ActivityLevel.ModeratelyActive => 1.55m,
                ActivityLevel.VeryActive => 1.725m,
                ActivityLevel.ExtremelyActive => 1.9m,
                _ => 1.2m
            };
            int maintenanceCalories = (int)Math.Round(bmr * multiplier);

            // Step 3: how many calories to take away or add each day
            // lbs per week x 3500 calories, spread over 7 days
            // daily change = (lbs per week x 3500 calories) / 7 days. Example: losing 1 lb per week = -3500 / 7 = -500 calories per day
            int dailyChange = (int)Math.Round(weeklyChange * CaloriesPerPound / 7m);

            // Step 4: the daily target = maintenance calories + daily change
            int targetCalories = maintenanceCalories + dailyChange;

            // Rule: never go below the safe minimum calories per day
            int minCalories = dto.Sex == Sex.Male ? MinCaloriesMale : MinCaloriesFemale;
            if (targetCalories < minCalories)
            {
                throw new ArgumentException($"That goal would put you below the safe minimum of {minCalories} calories per day. Choose a longer time period.");
            }

            // Step 5: protein target = current weight in lbs x grams per lb (bulk 1.0, deficit 0.9, maintenance 0.8)
            decimal proteinPerLb = dto.Type switch
            {
                GoalType.Bulk => 1.0m,
                GoalType.Deficit => 0.9m,
                _ => 0.8m
            };
            int targetProtein = (int)Math.Round(dto.CurrentWeightLbs * proteinPerLb);

            return new GoalPlanDto
            {
                Type = dto.Type,
                MaintenanceCalories = maintenanceCalories,
                WeeklyChangeLbs = Math.Round(weeklyChange, 2),
                DailyCalorieChange = dailyChange,
                TargetCalories = targetCalories,
                TargetProtein = targetProtein,
                EstimatedEndDate = DateTime.Today.AddDays(weeks * 7)
            };
        }

        public async Task<GoalDto> CreateAsync(CreateGoalDto dto)
        {
            // Business rule: the user must exist.
            // ArgumentException is turned into a 400 Bad Request by the controller
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
            {
                throw new ArgumentException("User does not exist.");
            }

            // Run the calculator. If a rule fails, it throws and nothing is saved
            var plan = Calculate(dto);

            // Business rule: a user has only one active goal at a time,
            // so any older active goals are ended
            var oldGoals = await _context.Goals
                .Where(g => g.UserId == dto.UserId && g.IsActive)
                .ToListAsync();

            foreach (var oldGoal in oldGoals)
            {
                oldGoal.IsActive = false;
            }

            // Turn the input DTO and the calculated plan into a Goal entity (the database version)
            bool isMaintenance = dto.Type == GoalType.Maintenance;

            var goal = new Goal
            {
                UserId = dto.UserId,
                Type = dto.Type,
                StartWeightLbs = dto.CurrentWeightLbs,
                TargetWeightLbs = isMaintenance ? dto.CurrentWeightLbs : dto.TargetWeightLbs,
                WeeksToReach = isMaintenance ? 0 : dto.WeeksToReach,
                TargetCalories = plan.TargetCalories,
                TargetProtein = plan.TargetProtein,
                StartDate = DateTime.Today,
                IsActive = true
            };

            _context.Goals.Add(goal);

            // The new target also becomes the user's daily calorie goal
            // so the daily summary shows calories remaining against it
            user.DailyCalorieGoal = plan.TargetCalories;

            // One save for everything, so either all of it is saved or none of it is
            await _context.SaveChangesAsync();

            return MapToDto(goal);
        }

        public async Task<GoalDto?> GetByIdAsync(int id)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal == null)
            {
                return null;
            }

            return MapToDto(goal);
        }

        public async Task<GoalDto?> GetActiveByUserAsync(int userId)
        {
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g => g.UserId == userId && g.IsActive);

            if (goal == null)
            {
                return null;
            }

            return MapToDto(goal);
        }

        public async Task<List<GoalDto>?> GetByUserAsync(int userId)
        {
            bool userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return null;
            }

            // Newest goal first
            var goals = await _context.Goals
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.Id)
                .ToListAsync();

            return goals.Select(MapToDto).ToList();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal == null)
            {
                return false;
            }

            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync();
            return true;
        }

        // Turns a Goal (database version) into a GoalDto (the version we send out)
        private static GoalDto MapToDto(Goal goal)
        {
            return new GoalDto
            {
                Id = goal.Id,
                UserId = goal.UserId,
                Type = goal.Type,
                StartWeightLbs = goal.StartWeightLbs,
                TargetWeightLbs = goal.TargetWeightLbs,
                WeeksToReach = goal.WeeksToReach,
                TargetCalories = goal.TargetCalories,
                TargetProtein = goal.TargetProtein,
                StartDate = goal.StartDate,
                EndDate = goal.StartDate.AddDays(goal.WeeksToReach * 7),
                IsActive = goal.IsActive
            };
        }
    }
}