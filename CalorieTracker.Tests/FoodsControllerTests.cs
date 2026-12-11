using CalorieTracker.Api.Controllers;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CalorieTracker.Tests
{
    // Tests for FoodsController. The real FoodService is replaced by a mock, so these tests
    // only check what the controller does with the services answer (which status code it returns)
    [TestClass]
    public class FoodsControllerTests
    {
        private Mock<IFoodService> _mockService = null!;
        private FoodsController _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            // A new mock and a new controller before every test, so no test affects another
            _mockService = new Mock<IFoodService>();
            _controller = new FoodsController(_mockService.Object);
        }

        [TestMethod]
        public async Task GetFood_UnknownId_ReturnsNotFound()
        {
            // Arrange: the service finds nothing
            _mockService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((FoodDto?)null);

            // Act
            var result = await _controller.GetFood(99);

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task CreateFood_ValidFood_ReturnsCreatedAndCallsServiceOnce()
        {
            // Arrange
            var input = new CreateFoodDto { UserId = 1, Name = "Banana", Calories = 105 };
            var created = new FoodDto { Id = 5, Name = "Banana", Calories = 105, UserId = 1 };
            _mockService.Setup(s => s.CreateAsync(input)).ReturnsAsync(created);

            // Act
            var result = await _controller.CreateFood(input);

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(CreatedAtActionResult));
            _mockService.Verify(s => s.CreateAsync(input), Times.Once);
        }

        [TestMethod]
        public async Task CreateFood_DuplicateName_ReturnsConflict()
        {
            // Arrange: the service throws, like it does when the name is already used
            _mockService.Setup(s => s.CreateAsync(It.IsAny<CreateFoodDto>()))
                .ThrowsAsync(new InvalidOperationException("You already have a saved food with the same name."));

            // Act
            var result = await _controller.CreateFood(new CreateFoodDto { UserId = 1, Name = "Banana", Calories = 105 });

            // Assert
            var conflict = result.Result as ConflictObjectResult;
            Assert.IsNotNull(conflict);
            Assert.AreEqual("You already have a saved food with the same name.", conflict.Value);
        }

        [TestMethod]
        public async Task DeleteFood_FoodHasBeenLogged_ReturnsConflict()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteAsync(3))
                .ThrowsAsync(new InvalidOperationException("This food has been logged and cant be deleted."));

            // Act
            var result = await _controller.DeleteFood(3);

            // Assert
            Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        }
    }
}