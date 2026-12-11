using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using CalorieTracker.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Tests
{
    // Tests for FoodLogService, using a fresh in-memory database for every test
    [TestClass]
    public class FoodLogServiceTests
    {
        private AppDbContext _context = null!;
        private FoodLogService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _service = new FoodLogService(_context);

            // Two users, and one saved food (400 calories, 40 g protein) that belongs to user 1
            _context.Users.Add(new User { Id = 1, Name = "andrew", PasswordHash = "x", DailyCalorieGoal = 2000 });
            _context.Users.Add(new User { Id = 2, Name = "sam", PasswordHash = "x", DailyCalorieGoal = 2000 });
            _context.Foods.Add(new Food { Id = 1, Name = "Test meal", Calories = 400, Protein = 40, Carbs = 20, Fats = 10, UserId = 1 });
            _context.SaveChanges();
        }

        [TestMethod]
        public async Task GetDailySummaryAsync_HalfServing_AppliesThePercentage()
        {
            // Arrange: log half of the 400 calorie meal
            await _service.CreateAsync(new CreateFoodLogDto { UserId = 1, FoodId = 1, PercentageConsumed = 50 });

            // Act
            var summary = await _service.GetDailySummaryAsync(1, DateTime.Today);

            // Assert: 50 percent of 400 calories and 40 g protein
            Assert.IsNotNull(summary);
            Assert.AreEqual(1, summary.EntryCount);
            Assert.AreEqual(200m, summary.TotalCalories);
            Assert.AreEqual(20m, summary.TotalProtein);
            Assert.AreEqual(1800m, summary.CaloriesRemaining);
        }

        [TestMethod]
        public async Task CreateAsync_FoodOfAnotherUser_ThrowsArgumentException()
        {
            // Arrange: user 2 tries to log the food that belongs to user 1
            var dto = new CreateFoodLogDto { UserId = 2, FoodId = 1, PercentageConsumed = 100 };

            // Act and Assert
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => _service.CreateAsync(dto));
            StringAssert.Contains(ex.Message, "does not belong");
        }

        [TestMethod]
        public async Task CreateAsync_FutureTime_ThrowsArgumentException()
        {
            // Arrange: a time two hours from now
            var dto = new CreateFoodLogDto
            {
                UserId = 1,
                FoodId = 1,
                PercentageConsumed = 100,
                LoggedAt = DateTime.Now.AddHours(2)
            };

            // Act and Assert
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => _service.CreateAsync(dto));
            StringAssert.Contains(ex.Message, "future");
        }
    }
}