using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Api.Controllers
{
    // The controller only deals with HTTP: it receives a request, asks the service to do the work,
    // and sends back the right status code. It has no business rules and never touches the actual database
    [Route("api/[controller]")]   // [controller] becomes "Users", so the base address is api/Users
    [ApiController]               // makes the API automatically send a 400 error when validation fails
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        // ASP.NET Core gives us the service automatically,
        // because we registered it in Program.cs
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")] // GET: api/Users/5
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(user); // 200 OK
        }

        [HttpPut("{id}/profile")] // PUT: api/Users/5/profile
        public async Task<ActionResult<UserDto>> UpdateProfile(int id, UpdateProfileDto dto)
        {
            try
            {
                var user = await _userService.UpdateProfileAsync(id, dto);
                if (user == null)
                {
                    return NotFound(); // 404 Not Found
                }

                return Ok(user); // 200 OK (with the updated user, so the client can see the profile is complete)
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // 400 Bad Request (the birthday is not valid)
            }
        }

        [HttpPost("register")] // POST: api/Users/register
        public async Task<ActionResult<UserDto>> Register(RegisterUserDto dto)
        {
            try
            {
                var created = await _userService.RegisterAsync(dto);

                // 201 Created. It also tells the client where to find the new user (GetUser).
                return CreatedAtAction(nameof(GetUser), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                // The service threw an error because the name is taken (a business rule failed)
                return Conflict(ex.Message); // 409 Conflict with error message
            }
        }

        [HttpPost("login")] // POST: api/Users/login
        public async Task<ActionResult<UserDto>> Login(LoginDto dto)
        {
            var user = await _userService.LoginAsync(dto);
            if (user == null)
            {
                return Unauthorized("Invalid name or password."); // 401 Unauthorized
            }

            return Ok(user); // 200 OK
        }
    }
}