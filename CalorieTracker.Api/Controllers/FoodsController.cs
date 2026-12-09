using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Api.Controllers
{
    // Only deals with HTTP: it calls the service and turns the result into a status code
    // No business rules here and no DbContext
    [Route("api/[controller]")]
    [ApiController]
    public class FoodsController : ControllerBase
    {
        private readonly IFoodService _foodService;

        public FoodsController(IFoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet] // GET: api/Foods?userId=1
        public async Task<ActionResult<IEnumerable<FoodDto>>> GetFoods(int userId)
        {
            var foods = await _foodService.GetByUserAsync(userId);
            if (foods == null)
            {
                return NotFound(); // 404 Not Found (that user does not exist)
            }

            return Ok(foods); // 200 OK
        }

        [HttpGet("{id}")] // GET: api/Foods/5
        public async Task<ActionResult<FoodDto>> GetFood(int id)
        {
            var food = await _foodService.GetByIdAsync(id);
            if (food == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(food); // 200 OK
        }

        [HttpPost] // POST: api/Foods
        public async Task<ActionResult<FoodDto>> CreateFood(CreateFoodDto dto)
        {
            try
            {
                var created = await _foodService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetFood), new { id = created.Id }, created); // 201 Created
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

        [HttpPut("{id}")] // PUT: api/Foods/5
        public async Task<IActionResult> UpdateFood(int id, UpdateFoodDto dto)
        {
            try
            {
                var result = await _foodService.UpdateAsync(id, dto);
                if (!result)
                {
                    return NotFound(); // 404 Not Found
                }

                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // 409 Conflict with error message (duplicate name)
            }
        }

        [HttpDelete("{id}")] // DELETE: api/Foods/5
        public async Task<IActionResult> DeleteFood(int id)
        {
            try
            {
                var result = await _foodService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(); // 404 Not Found
                }

                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // 409 Conflict with error message (food has been logged)
            }
        }
    }
}