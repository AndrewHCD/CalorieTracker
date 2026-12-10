using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Api.Controllers
{
    // Only deals with HTTP: it calls the service and turns the result into a status code
    // No business rules here and no DbContext.
    // In every action, "userId" is the user who is making the request
    [Route("api/[controller]")]
    [ApiController]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet] // GET: api/Groups?userId=1 (the groups this user belongs to)
        public async Task<ActionResult<IEnumerable<GroupDto>>> GetGroups(int userId)
        {
            var groups = await _groupService.GetByUserAsync(userId);
            if (groups == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(groups); // 200 OK
        }

        [HttpGet("{id}")] // GET: api/Groups/5?userId=1
        public async Task<ActionResult<GroupDto>> GetGroup(int id, int userId)
        {
            try
            {
                var group = await _groupService.GetByIdAsync(id, userId);
                if (group == null)
                {
                    return NotFound(); // 404 Not Found
                }

                return Ok(group); // 200 OK
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not a member)
            }
        }

        [HttpGet("{id}/members")] // GET: api/Groups/5/members?userId=1
        public async Task<ActionResult<IEnumerable<GroupMemberDto>>> GetMembers(int id, int userId)
        {
            try
            {
                var members = await _groupService.GetMembersAsync(id, userId);
                if (members == null)
                {
                    return NotFound(); // 404 Not Found
                }

                return Ok(members); // 200 OK
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not a member)
            }
        }

        [HttpGet("{id}/intake")] // GET: api/Groups/5/intake?userId=1&date=2026-12-09
        public async Task<ActionResult<IEnumerable<MemberIntakeDto>>> GetIntake(int id, int userId, DateTime? date)
        {
            try
            {
                // If no date is given, use today
                var intake = await _groupService.GetIntakeAsync(id, userId, date ?? DateTime.Today);
                if (intake == null)
                {
                    return NotFound(); // 404 Not Found
                }

                return Ok(intake); // 200 OK
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not a member)
            }
        }

        [HttpGet("primary")] // GET: api/Groups/primary?userId=1 (the group whose members show in the dashboard menu)
        public async Task<ActionResult<GroupDto>> GetPrimaryGroup(int userId)
        {
            var group = await _groupService.GetPrimaryAsync(userId);
            if (group == null)
            {
                return NotFound(); // 404 Not Found (the user is in no groups)
            }

            return Ok(group); // 200 OK
        }

        [HttpPut("{id}/primary")] // PUT: api/Groups/5/primary?userId=1
        public async Task<IActionResult> SetPrimaryGroup(int id, int userId)
        {
            try
            {
                var result = await _groupService.SetPrimaryAsync(id, userId);
                if (!result)
                {
                    return NotFound(); // 404 Not Found
                }

                return NoContent(); // 204 No Content
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not a member)
            }
        }

        [HttpGet("{id}/members/{memberUserId}/dashboard")] // GET: api/Groups/5/members/2/dashboard?userId=1&date=2026-12-09
        public async Task<ActionResult<MemberDashboardDto>> GetMemberDashboard(int id, int memberUserId, int userId, DateTime? date)
        {
            try
            {
                // If no date is given, use today
                var dashboard = await _groupService.GetMemberDashboardAsync(id, memberUserId, userId, date ?? DateTime.Today);
                if (dashboard == null)
                {
                    return NotFound(); // 404 Not Found (no such group, or that person is not in it)
                }

                return Ok(dashboard); // 200 OK
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (you are not a member)
            }
        }

        [HttpPost] // POST: api/Groups
        public async Task<ActionResult<GroupDto>> CreateGroup(CreateGroupDto dto)
        {
            try
            {
                var created = await _groupService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetGroup), new { id = created.Id, userId = dto.UserId }, created); // 201 Created
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (the user does not exist)
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // 409 Conflict with error message (duplicate name)
            }
        }

        [HttpPost("join")] // POST: api/Groups/join
        public async Task<ActionResult<GroupDto>> JoinGroup(JoinGroupDto dto)
        {
            try
            {
                var group = await _groupService.JoinAsync(dto);
                return Ok(group); // 200 OK
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (user or invite code is not valid)
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // 409 Conflict with error message (already a member)
            }
        }

        [HttpDelete("{id}/members/{memberUserId}")] // DELETE: api/Groups/5/members/2?userId=1
        public async Task<IActionResult> RemoveMember(int id, int memberUserId, int userId)
        {
            try
            {
                var result = await _groupService.RemoveMemberAsync(id, memberUserId, userId);
                if (!result)
                {
                    return NotFound(); // 404 Not Found (no such group, or that user is not a member)
                }

                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // 409 Conflict with error message (the owner can't leave)
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not the owner)
            }
        }

        [HttpDelete("{id}")] // DELETE: api/Groups/5?userId=1
        public async Task<IActionResult> DeleteGroup(int id, int userId)
        {
            try
            {
                var result = await _groupService.DeleteAsync(id, userId);
                if (!result)
                {
                    return NotFound(); // 404 Not Found
                }

                return NoContent(); // 204 No Content
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message); // 403 Forbidden (not the owner)
            }
        }
    }
}