using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Api.Controllers
{
    // Only deals with HTTP: it calls the service and turns the result into a status code.
    // No business rules here and no DbContext
    [Route("api/[controller]")]
    [ApiController]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalService _goalService;

        public GoalsController(IGoalService goalService)
        {
            _goalService = goalService;
        }

        [HttpGet] // GET: api/Goals?userId=1
        public async Task<ActionResult<IEnumerable<GoalDto>>> GetGoals(int userId)
        {
            var goals = await _goalService.GetByUserAsync(userId);
            if (goals == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(goals); // 200 OK
        }

        [HttpGet("active")] // GET: api/Goals/active?userId=1
        public async Task<ActionResult<GoalDto>> GetActiveGoal(int userId)
        {
            var goal = await _goalService.GetActiveByUserAsync(userId);
            if (goal == null)
            {
                return NotFound(); // 404 Not Found (no active goal)
            }

            return Ok(goal); // 200 OK
        }

        [HttpGet("{id}")] // GET: api/Goals/5
        public async Task<ActionResult<GoalDto>> GetGoal(int id)
        {
            var goal = await _goalService.GetByIdAsync(id);
            if (goal == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(goal); // 200 OK
        }

        [HttpPost("calculate")] // POST: api/Goals/calculate (works out the plan, saves nothing)
        public ActionResult<GoalPlanDto> Calculate(CreateGoalDto dto)
        {
            try
            {
                var plan = _goalService.Calculate(dto);
                return Ok(plan); // 200 OK
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (a business rule failed)
            }
        }

        [HttpPost] // POST: api/Goals
        public async Task<ActionResult<GoalDto>> CreateGoal(CreateGoalDto dto)
        {
            try
            {
                var created = await _goalService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetGoal), new { id = created.Id }, created); // 201 Created
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (a business rule failed)
            }
        }

        [HttpDelete("{id}")] // DELETE: api/Goals/5
        public async Task<IActionResult> DeleteGoal(int id)
        {
            var result = await _goalService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(); // 404 Not Found
            }

            return NoContent(); // 204 No Content
        }
    }
}