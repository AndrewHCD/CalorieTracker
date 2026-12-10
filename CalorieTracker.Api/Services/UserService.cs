using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Services
{
    // For users there are two rules:
    // names must be unique, and passwords must never be stored as plain text
    // ONly talks to the database (through the DbContext)
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        // PasswordHasher is a tool that comes built into ASP.NET Core
        // We use it so we never save the real password. We save a "hash" instead:
        // a scrambled version that can't be turned back into the password
        // if someone got into the database, they would not see anyones password
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        // DbContext is handed to us by ASP.NET Core (dependency injection)
        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> RegisterAsync(RegisterUserDto dto)
        {
            // Business rule: no two users can have the same name.
            // The database also blocks duplicates, but this also checks
            // gives a message instead of a database error
            await EnsureNameIsUniqueAsync(dto.Name);

            // turns the input DTO into a User entity (the database version)
            // set the fields ourselves, so the client cant choose their own Id or hash
            var user = new User
            {
                Name = dto.Name,
                DailyCalorieGoal = dto.DailyCalorieGoal
            };

            // scramble the typed password and store only the scrambled version
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return MapToDto(user);
        }

        public async Task<UserDto?> LoginAsync(LoginDto dto)
        {
            // search for a user with this name
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == dto.Name);
            if (user == null)
            {
                return null;
            }

            // hash cannot be changed back into a password so we check it by rehashing the input
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            // "Name not found" and "wrong password" both return null aka a error message and is the same so if someone wants to break in,
            // they wont know which is the error/ field it is
            return MapToDto(user);
        }

        public async Task<UserDto?> UpdateProfileAsync(int id, UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return null;
            }

            // Business rule: the birthday must give an age between 13 and 100.
            // A birthday in the future gives a negative age, so it fails this check too.
            int? age = CalculateAge(dto.DateOfBirth);
            if (age == null || age < 13 || age > 100)
            {
                throw new ArgumentException("Birthday must give an age between 13 and 100.");
            }

            user.DateOfBirth = dto.DateOfBirth!.Value.Date;
            user.Sex = dto.Sex;
            user.HeightCm = dto.HeightCm;

            await _context.SaveChangesAsync();
            return MapToDto(user);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            // FindAsync looks a user up by their Id
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return null;
            }

            return MapToDto(user);
        }

        // Helper for the unique name rule. If the name is taken it throws an error,
        // and the controller turns that error into a 409 Conflict 
        // (409 :a request cannot be completed because it conflicts with the current state of the target resource on the server)
        private async Task EnsureNameIsUniqueAsync(string name)
        {
            bool exists = await _context.Users.AnyAsync(u => u.Name == name);
            if (exists)
            {
                throw new InvalidOperationException("A user with the same name already exists.");
            }
        }

        // Works out an age in years from a birthday. The age is never stored, so it cant go out of date.
        private static int? CalculateAge(DateTime? dateOfBirth)
        {
            if (dateOfBirth == null)
            {
                return null;
            }

            DateTime today = DateTime.Today;
            int age = today.Year - dateOfBirth.Value.Year;

            // If this year's birthday has not happened yet, they are a year younger
            if (dateOfBirth.Value.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        // Turns a User (database version) into a UserDto (the version we send out).
        // We copy only the safe fields, so the PasswordHash is left behind.
        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                DailyCalorieGoal = user.DailyCalorieGoal,
                DateOfBirth = user.DateOfBirth,
                Sex = user.Sex,
                HeightCm = user.HeightCm,
                Age = CalculateAge(user.DateOfBirth),
                IsProfileComplete = user.DateOfBirth != null && user.Sex != null && user.HeightCm != null
            };
        }
    }
}