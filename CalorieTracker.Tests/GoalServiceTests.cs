using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using CalorieTracker.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Tests
{
    // Tests for the deficit / bulk calculator in GoalService.
    // Calculate only does maths, but the service needs a DbContext, so it gets an empty in-memory one.
    [TestClass]
    public class GoalServiceTests
    {
        private GoalService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _service = new GoalService(new AppDbContext(options));
        }

        // Helper: the example person used in most tests (male, 25, 180 cm, 200 lbs, moderately active)
        private static CreateGoalDto ExamplePerson(GoalType type, decimal targetWeight, int weeks)
        {
            return new CreateGoalDto
            {
                UserId = 1,
                Type = type,
                Sex = Sex.Male,
                Age = 25,
                HeightCm = 180,
                ActivityLevel = ActivityLevel.ModeratelyActive,
                CurrentWeightLbs = 200,
                TargetWeightLbs = targetWeight,
                WeeksToReach = weeks
            };
        }

        [TestMethod]
        public void Calculate_DeficitTenPoundsInTenWeeks_ReturnsExpectedTargets()
        {
            // Arrange: lose 1 lb per week
            var dto = ExamplePerson(GoalType.Deficit, 190, 10);

            // Act
            var plan = _service.Calculate(dto);

            // Assert: maintenance 2964, minus 500 a day = 2464, protein 200 x 0.9 = 180
            Assert.AreEqual(2964, plan.MaintenanceCalories);
            Assert.AreEqual(-500, plan.DailyCalorieChange);
            Assert.AreEqual(2464, plan.TargetCalories);
            Assert.AreEqual(180, plan.TargetProtein);
        }

        [TestMethod]
        public void Calculate_BulkTenPoundsInTwentyWeeks_ReturnsExpectedTargets()
        {
            // Arrange: gain half a pound per week
            var dto = ExamplePerson(GoalType.Bulk, 210, 20);

            // Act
            var plan = _service.Calculate(dto);

            // Assert: maintenance 2964, plus 250 a day = 3214, protein 200 x 1.0 = 200
            Assert.AreEqual(250, plan.DailyCalorieChange);
            Assert.AreEqual(3214, plan.TargetCalories);
            Assert.AreEqual(200, plan.TargetProtein);
        }

        [TestMethod]
        public void Calculate_LosingTooFast_ThrowsArgumentException()
        {
            // Arrange: 10 lbs in 2 weeks is 5 lbs per week, and the limit is 2
            var dto = ExamplePerson(GoalType.Deficit, 190, 2);

            // Act and Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.Calculate(dto));
            StringAssert.Contains(ex.Message, "too fast");
        }

        [TestMethod]
        public void Calculate_TargetBelowMinimumCalories_ThrowsArgumentException()
        {
            // Arrange: a small woman losing 2 lbs per week would end up under 1200 calories
            var dto = new CreateGoalDto
            {
                UserId = 1,
                Type = GoalType.Deficit,
                Sex = Sex.Female,
                Age = 30,
                HeightCm = 160,
                ActivityLevel = ActivityLevel.Sedentary,
                CurrentWeightLbs = 130,
                TargetWeightLbs = 122,
                WeeksToReach = 4
            };

            // Act and Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.Calculate(dto));
            StringAssert.Contains(ex.Message, "safe minimum");
        }

        [TestMethod]
        public void Calculate_DeficitWithHigherTargetWeight_ThrowsArgumentException()
        {
            // Arrange: a deficit goal must lower the weight, but the target is higher
            var dto = ExamplePerson(GoalType.Deficit, 210, 10);

            // Act and Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.Calculate(dto));
            StringAssert.Contains(ex.Message, "lower than the current weight");
        }
    }
}