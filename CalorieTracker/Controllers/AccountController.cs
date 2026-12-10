using System.Net;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    // Handles register, login and logout. This controller never touches a database:
    // every action sends a request to the API with HttpClient.
    public class AccountController : Controller
    {
        private readonly HttpClient _client;

        // ASP.NET Core gives us the factory, and we ask it for the HttpClient we set up in Program.cs 
        // (create and returns objects that the code doesnt need to worry about how its build)
        // used rather than http client because of the example since factory manages connections and lets us set the api address once in program.cs
        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) // check for validation errors
            {
                return View(vm);
            }

            // Map ViewModel -> DTO (only the fields the API needs)
            var dto = new RegisterUserDto
            {
                Name = vm.Name,
                Password = vm.Password,
                DailyCalorieGoal = vm.DailyCalorieGoal
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/Users/register", dto);

                if (response.IsSuccessStatusCode) // 201 Created
                {
                    // Log the new user in straight away
                    var user = await response.Content.ReadFromJsonAsync<UserDto>();
                    StartSession(user!);
                    return RedirectToAction("Index", "Home");
                }
                else if (response.StatusCode == HttpStatusCode.Conflict) // 409 name already taken
                {
                    // Show the APIs own message next to the Name field
                    ModelState.AddModelError("Name", await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while creating the account.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm); // show the form again with the errors
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = new LoginDto
            {
                Name = vm.Name,
                Password = vm.Password
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/Users/login", dto);

                if (response.IsSuccessStatusCode) // 200 OK
                {
                    var user = await response.Content.ReadFromJsonAsync<UserDto>();
                    StartSession(user!);
                    return RedirectToAction("Index", "Home");
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized) // 401 wrong name or password
                {
                    ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while logging in.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Forget everything stored for this visitor
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Helper: remembers who logged in. Other pages read these two values from the session.
        private void StartSession(UserDto user)
        {
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetInt32("ProfileComplete", user.IsProfileComplete ? 1 : 0);
        }
    }
}