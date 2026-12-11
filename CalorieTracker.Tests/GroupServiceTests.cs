using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using CalorieTracker.Api.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CalorieTracker.Tests
{
    // Tests for GroupService. It uses an in-memory database, and the two other services it needs
    // (food logs and goals) are not part of these tests, so they get empty mocks.
    [TestClass]
    public class GroupServiceTests
    {
        private GroupService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);

            // Three users: user 1 will be the owner
            context.Users.Add(new User { Id = 1, Name = "andrew", PasswordHash = "x", DailyCalorieGoal = 2000 });
            context.Users.Add(new User { Id = 2, Name = "sam", PasswordHash = "x", DailyCalorieGoal = 2000 });
            context.Users.Add(new User { Id = 3, Name = "mia", PasswordHash = "x", DailyCalorieGoal = 2000 });
            context.SaveChanges();

            _service = new GroupService(context, Mock.Of<IFoodLogService>(), Mock.Of<IGoalService>());
        }

        [TestMethod]
        public async Task CreateAsync_ValidGroup_GeneratesInviteCodeAndAddsOwnerAsMember()
        {
            // Arrange
            var dto = new CreateGroupDto { UserId = 1, Name = "Do Family" };

            // Act
            var group = await _service.CreateAsync(dto);

            // Assert: an 8 character code, and the owner is the one member
            Assert.AreEqual(8, group.InviteCode.Length);
            Assert.AreEqual(1, group.MemberCount);
            Assert.AreEqual("andrew", group.OwnerName);
        }

        [TestMethod]
        public async Task JoinAsync_WrongInviteCode_ThrowsArgumentException()
        {
            // Arrange
            await _service.CreateAsync(new CreateGroupDto { UserId = 1, Name = "Do Family" });

            // Act and Assert
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => _service.JoinAsync(new JoinGroupDto { UserId = 2, InviteCode = "WRONG123" }));
            StringAssert.Contains(ex.Message, "not valid");
        }

        [TestMethod]
        public async Task JoinAsync_AlreadyAMember_ThrowsInvalidOperationException()
        {
            // Arrange: the owner is already a member of their own group
            var group = await _service.CreateAsync(new CreateGroupDto { UserId = 1, Name = "Do Family" });

            // Act and Assert
            await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _service.JoinAsync(new JoinGroupDto { UserId = 1, InviteCode = group.InviteCode }));
        }

        [TestMethod]
        public async Task RemoveMemberAsync_NonOwnerRemovesAnotherMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange: user 1 owns the group, users 2 and 3 are members
            var group = await _service.CreateAsync(new CreateGroupDto { UserId = 1, Name = "Do Family" });
            await _service.JoinAsync(new JoinGroupDto { UserId = 2, InviteCode = group.InviteCode });
            await _service.JoinAsync(new JoinGroupDto { UserId = 3, InviteCode = group.InviteCode });

            // Act and Assert: user 2 (not the owner) tries to remove user 3
            await Assert.ThrowsExceptionAsync<UnauthorizedAccessException>(
                () => _service.RemoveMemberAsync(group.Id, 3, 2));
        }
    }
}