using CalorieTracker.Api.Controllers;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CalorieTracker.Tests
{
    // Tests for UsersController (register and login), with a mocked UserService
    [TestClass]
    public class UsersControllerTests
    {
        private Mock<IUserService> _mockService = null!;
        private UsersController _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockService = new Mock<IUserService>();
            _controller = new UsersController(_mockService.Object);
        }

        [TestMethod]
        public async Task Login_WrongPassword_ReturnsUnauthorized()
        {
            // Arrange: the service returns null when the name or password is wrong
            _mockService.Setup(s => s.LoginAsync(It.IsAny<LoginDto>())).ReturnsAsync((UserDto?)null);

            // Act
            var result = await _controller.Login(new LoginDto { Name = "andrew", Password = "wrong" });

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(UnauthorizedObjectResult));
        }

        [TestMethod]
        public async Task Register_DuplicateName_ReturnsConflict()
        {
            // Arrange
            _mockService.Setup(s => s.RegisterAsync(It.IsAny<RegisterUserDto>()))
                .ThrowsAsync(new InvalidOperationException("A user with the same name already exists."));

            // Act
            var result = await _controller.Register(new RegisterUserDto { Name = "andrew", Password = "password123" });

            // Assert
            var conflict = result.Result as ConflictObjectResult;
            Assert.IsNotNull(conflict);
            Assert.AreEqual("A user with the same name already exists.", conflict.Value);
        }
    }
}