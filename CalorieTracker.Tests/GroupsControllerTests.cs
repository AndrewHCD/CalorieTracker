using CalorieTracker.Api.Controllers;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CalorieTracker.Tests
{
    // Tests for GroupsController, with a mocked GroupService
    [TestClass]
    public class GroupsControllerTests
    {
        private Mock<IGroupService> _mockService = null!;
        private GroupsController _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockService = new Mock<IGroupService>();
            _controller = new GroupsController(_mockService.Object);
        }

        [TestMethod]
        public async Task GetGroup_NotAMember_Returns403()
        {
            // Arrange: the service refuses because user 2 is not in group 1
            _mockService.Setup(s => s.GetByIdAsync(1, 2))
                .ThrowsAsync(new UnauthorizedAccessException("You are not a member of this group."));

            // Act
            var result = await _controller.GetGroup(1, 2);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(403, objectResult.StatusCode);
        }

        [TestMethod]
        public async Task JoinGroup_InvalidCode_ReturnsBadRequest()
        {
            // Arrange
            _mockService.Setup(s => s.JoinAsync(It.IsAny<JoinGroupDto>()))
                .ThrowsAsync(new ArgumentException("Invite code is not valid."));

            // Act
            var result = await _controller.JoinGroup(new JoinGroupDto { UserId = 2, InviteCode = "WRONG123" });

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }
    }
}