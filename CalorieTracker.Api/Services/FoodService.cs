using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Services
{
    // Business rules for saved foods:
    // 1. The user must exist before they can save a food
    // 2. A user can't have two foods with the same name
    // 3. A food that has been logged can't be deleted
    public class FoodService : IFoodService
    {
        private readonly AppDbContext _context;

        public FoodService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FoodDto>?> GetByUserAsync(int userId)
        {
            // If the user does not exist, return null (the controller turns this into a 404)
            bool userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return null;
            }

            // Select() builds the DTOs straight from the database query,
            // so we only pull the columns we need. The list is sorted by name.
            return await _context.Foods
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.Name)
                .Select(f => new FoodDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Calories = f.Calories,
                    Protein = f.Protein,
                    Carbs = f.Carbs,
                    Fats = f.Fats,
                    Fiber = f.Fiber,
                    Sugar = f.Sugar,
                    Sodium = f.Sodium,
                    UserId = f.UserId
                })
                .ToListAsync();
        }

        public async Task<FoodDto?> GetByIdAsync(int id)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null)
            {
                return null;
            }

            return MapToDto(food);
        }

        public async Task<FoodDto> CreateAsync(CreateFoodDto dto)
        {
            // Business rule: the user must exist.
            // ArgumentException is turned into a 400 Bad Request by the controller.
            bool userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
            {
                throw new ArgumentException("User does not exist.");
            }

            // Business rule: this user cant save two foods with the same name
            await EnsureNameIsUniqueAsync(dto.UserId, dto.Name);

            // Turn the input DTO into a Food entity (the database version)
            var food = new Food
            {
                Name = dto.Name,
                Calories = dto.Calories ?? 0,
                Protein = dto.Protein,
                Carbs = dto.Carbs,
                Fats = dto.Fats,
                Fiber = dto.Fiber,
                Sugar = dto.Sugar,
                Sodium = dto.Sodium,
                UserId = dto.UserId
            };

            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            return MapToDto(food);
        }

        public async Task<bool> UpdateAsync(int id, UpdateFoodDto dto)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null)
            {
                return false;
            }

            // Business rule: the new name cant match another food of the same user
            // We pass the foods own id so it does not count as a duplicate of itself
            await EnsureNameIsUniqueAsync(food.UserId, dto.Name, id);

            food.Name = dto.Name;
            food.Calories = dto.Calories ?? 0;
            food.Protein = dto.Protein;
            food.Carbs = dto.Carbs;
            food.Fats = dto.Fats;
            food.Fiber = dto.Fiber;
            food.Sugar = dto.Sugar;
            food.Sodium = dto.Sodium;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null)
            {
                return false;
            }

            // Business rule: a food that has been logged cant be deleted
            // otherwise the user's old food logs would lose their food
            bool isLogged = await _context.FoodLogs.AnyAsync(fl => fl.FoodId == id);
            if (isLogged)
            {
                throw new InvalidOperationException("This food has been logged and can't be deleted.");
            }

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper for the unique name rule. It checks this user's foods only (other users
        // can use the same name). The id is 0 when creating, so nothing is skipped
        // If a duplicate is found it throws an error, and the controller turns it into a 409 Conflict
        private async Task EnsureNameIsUniqueAsync(int userId, string name, int id = 0)
        {
            bool exists = await _context.Foods.AnyAsync(f => f.UserId == userId && f.Name == name && f.Id != id);
            if (exists)
            {
                throw new InvalidOperationException("You already have a saved food with the same name.");
            }
        }

        // Turns a Food (database version) into a FoodDto (the version we send out)
        private static FoodDto MapToDto(Food food)
        {
            return new FoodDto
            {
                Id = food.Id,
                Name = food.Name,
                Calories = food.Calories,
                Protein = food.Protein,
                Carbs = food.Carbs,
                Fats = food.Fats,
                Fiber = food.Fiber,
                Sugar = food.Sugar,
                Sodium = food.Sodium,
                UserId = food.UserId
            };
        }
    }
}