using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Api.Controllers
{
    // Only deals with HTTP: it calls the service and turns the result into a status code
    // No business rules here and no DbContext
    [Route("api/[controller]")]
    [ApiController]
    public class FoodLogsController : ControllerBase
    {
        private readonly IFoodLogService _foodLogService;

        public FoodLogsController(IFoodLogService foodLogService)
        {
            _foodLogService = foodLogService;
        }

        [HttpGet] // GET: api/FoodLogs?userId=1&date=2026-12-09
        public async Task<ActionResult<IEnumerable<FoodLogDto>>> GetFoodLogs(int userId, DateTime? date)
        {
            // If no date is given, use today
            var logs = await _foodLogService.GetByDateAsync(userId, date ?? DateTime.Today);
            if (logs == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(logs); // 200 OK
        }

        [HttpGet("{id}")] // GET: api/FoodLogs/5
        public async Task<ActionResult<FoodLogDto>> GetFoodLog(int id)
        {
            var log = await _foodLogService.GetByIdAsync(id);
            if (log == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(log); // 200 OK
        }

        [HttpGet("summary")] // GET: api/FoodLogs/summary?userId=1&date=2026-12-09
        public async Task<ActionResult<DailySummaryDto>> GetDailySummary(int userId, DateTime? date)
        {
            var summary = await _foodLogService.GetDailySummaryAsync(userId, date ?? DateTime.Today);
            if (summary == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(summary); // 200 OK
        }

        [HttpGet("week")] // GET: api/FoodLogs/week?userId=1
        public async Task<ActionResult<IEnumerable<DailySummaryDto>>> GetWeek(int userId)
        {
            var week = await _foodLogService.GetWeekAsync(userId);
            if (week == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(week); // 200 OK
        }

        [HttpPost] // POST: api/FoodLogs
        public async Task<ActionResult<FoodLogDto>> CreateFoodLog(CreateFoodLogDto dto)
        {
            try
            {
                var created = await _foodLogService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetFoodLog), new { id = created.Id }, created); // 201 Created
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (a business rule failed)
            }
        }

        [HttpDelete("{id}")] // DELETE: api/FoodLogs/5
        public async Task<IActionResult> DeleteFoodLog(int id)
        {
            var result = await _foodLogService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(); // 404 Not Found
            }

            return NoContent(); // 204 No Content
        }
    }
}