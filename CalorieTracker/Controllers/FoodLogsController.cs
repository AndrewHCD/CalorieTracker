using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CalorieTracker.Controllers
{
    // The pages for logging food (the dashboard that lists the logs is on the Home page)
    [RequireLogin]
    public class FoodLogsController : Controller
    {
        private readonly HttpClient _client;

        public FoodLogsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        private int UserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: FoodLogs/Create
        public async Task<IActionResult> Create()
        {
            var vm = new LogFoodViewModel();
            await LoadFoods(vm);
            return View(vm);
        }

        // POST: FoodLogs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LogFoodViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFoods(vm); // the dropdown must be filled again
                return View(vm);
            }

            var dto = new CreateFoodLogDto
            {
                UserId = UserId,
                FoodId = vm.FoodId!.Value,
                PercentageConsumed = vm.PercentageConsumed,
                LoggedAt = vm.LoggedAt
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/FoodLogs", dto);

                if (response.IsSuccessStatusCode) // 201 Created
                {
                    return RedirectToAction("Index", "Home");
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest) // 400 a business rule failed
                {
                    // For example "You can't log food in the future."
                    ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while logging the food.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            await LoadFoods(vm);
            return View(vm);
        }

        // POST: FoodLogs/Delete/5 (the delete button on the dashboard)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, DateTime? date)
        {
            // Make sure the log really belongs to the logged-in user before deleting it
            var getResponse = await _client.GetAsync($"api/FoodLogs/{id}");
            if (!getResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var log = await getResponse.Content.ReadFromJsonAsync<FoodLogDto>();
            if (log == null || log.UserId != UserId)
            {
                return NotFound();
            }

            await _client.DeleteAsync($"api/FoodLogs/{id}"); // 204 No Content

            // Go back to the same day on the dashboard
            return RedirectToAction("Index", "Home", new { date = date?.ToString("yyyy-MM-dd") });
        }

        // Helper: fills the dropdown with the users saved foods
        private async Task LoadFoods(LogFoodViewModel vm)
        {
            var foods = await _client.GetFromJsonAsync<List<FoodDto>>($"api/Foods?userId={UserId}")
                        ?? new List<FoodDto>();

            vm.Foods = foods.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),
                Text = $"{f.Name} ({f.Calories:0.##} cal)"
            }).ToList();
        }
    }
}