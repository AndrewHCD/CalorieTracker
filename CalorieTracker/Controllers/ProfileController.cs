using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    // The profile page: birthday, sex and height, which the goal calculator needs.
    // RequireProfile = false because a new user has to reach this page before their profile exists.
    // Every other page sends them here until it is filled in.
    [RequireLogin(RequireProfile = false)]
    public class ProfileController : Controller
    {
        private readonly HttpClient _client;

        public ProfileController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        private int UserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: Profile
        public async Task<IActionResult> Index()
        {
            var user = await _client.GetFromJsonAsync<UserDto>($"api/Users/{UserId}");
            if (user == null)
            {
                return NotFound();
            }

            // The API sends the sex as text like "Male". Turn it back into the enum for the dropdown.
            Sex? sex = null;
            if (Enum.TryParse(user.Sex, out Sex parsed))
            {
                sex = parsed;
            }

            var vm = new ProfileViewModel
            {
                DateOfBirth = user.DateOfBirth,
                Sex = sex,
                HeightCm = user.HeightCm,
                Age = user.Age
            };

            return View(vm);
        }

        // POST: Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Map ViewModel -> DTO
            var dto = new UpdateProfileDto
            {
                DateOfBirth = vm.DateOfBirth,
                Sex = vm.Sex!.Value.ToString(),
                HeightCm = vm.HeightCm
            };

            try
            {
                var response = await _client.PutAsJsonAsync($"api/Users/{UserId}/profile", dto);

                if (response.IsSuccessStatusCode) // 200 OK
                {
                    var user = await response.Content.ReadFromJsonAsync<UserDto>();

                    // The first time the profile is saved, the rest of the site opens up
                    bool firstTime = HttpContext.Session.GetInt32("ProfileComplete") != 1;
                    HttpContext.Session.SetInt32("ProfileComplete", user!.IsProfileComplete ? 1 : 0);

                    if (firstTime)
                    {
                        return RedirectToAction("Index", "Home");
                    }

                    TempData["Message"] = "Profile saved.";
                    return RedirectToAction(nameof(Index));
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest) // 400 the birthday is not valid
                {
                    ModelState.AddModelError("DateOfBirth", await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving your profile.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }
    }
}