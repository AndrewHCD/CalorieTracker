using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    // The pages for the users saved foods. Every action sends requests to the API with HttpClient.
    // [RequireLogin] on the class means every page here needs a login.
    [RequireLogin]
    public class FoodsController : Controller
    {
        private readonly HttpClient _client;

        public FoodsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        // The id of the logged-in user, read from the session
        private int UserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: Foods
        public async Task<IActionResult> Index()
        {
            try
            {
                var foods = await _client.GetFromJsonAsync<List<FoodDto>>($"api/Foods?userId={UserId}");
                return View(foods ?? new List<FoodDto>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Could not load your foods. Is the API running?";
                return View(new List<FoodDto>());
            }
        }

        // GET: Foods/Create
        public IActionResult Create()
        {
            return View(new FoodFormViewModel());
        }

        // POST: Foods/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FoodFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Map ViewModel -> DTO. A blank optional number becomes 0.
            var dto = new CreateFoodDto
            {
                UserId = UserId,
                Name = vm.Name,
                Calories = vm.Calories ?? 0,
                Protein = vm.Protein ?? 0,
                Carbs = vm.Carbs ?? 0,
                Fats = vm.Fats ?? 0,
                Fiber = vm.Fiber ?? 0,
                Sugar = vm.Sugar ?? 0,
                Sodium = vm.Sodium ?? 0
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/Foods", dto);

                if (response.IsSuccessStatusCode) // 201 Created
                {
                    return RedirectToAction(nameof(Index));
                }
                else if (response.StatusCode == HttpStatusCode.Conflict) // 409 duplicate name
                {
                    ModelState.AddModelError("Name", await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the food.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // GET: Foods/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var food = await GetOwnFoodAsync(id);
            if (food == null)
            {
                return NotFound();
            }

            // Map DTO -> ViewModel to fill in the form
            var vm = new FoodFormViewModel
            {
                Id = food.Id,
                Name = food.Name,
                Calories = food.Calories,
                Protein = food.Protein,
                Carbs = food.Carbs,
                Fats = food.Fats,
                Fiber = food.Fiber,
                Sugar = food.Sugar,
                Sodium = food.Sodium
            };

            return View(vm);
        }

        // POST: Foods/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FoodFormViewModel vm)
        {
            if (id != vm.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Make sure the food really belongs to the logged-in user before changing it
            if (await GetOwnFoodAsync(id) == null)
            {
                return NotFound();
            }

            var dto = new UpdateFoodDto
            {
                Name = vm.Name,
                Calories = vm.Calories ?? 0,
                Protein = vm.Protein ?? 0,
                Carbs = vm.Carbs ?? 0,
                Fats = vm.Fats ?? 0,
                Fiber = vm.Fiber ?? 0,
                Sugar = vm.Sugar ?? 0,
                Sodium = vm.Sodium ?? 0
            };

            try
            {
                var response = await _client.PutAsJsonAsync($"api/Foods/{id}", dto);

                if (response.IsSuccessStatusCode) // 204 No Content
                {
                    return RedirectToAction(nameof(Index));
                }
                else if (response.StatusCode == HttpStatusCode.NotFound) // 404
                {
                    return NotFound();
                }
                else if (response.StatusCode == HttpStatusCode.Conflict) // 409 duplicate name
                {
                    ModelState.AddModelError("Name", await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the food.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // GET: Foods/Delete/5 (the "are you sure?" page)
        public async Task<IActionResult> Delete(int id)
        {
            var food = await GetOwnFoodAsync(id);
            if (food == null)
            {
                return NotFound();
            }

            return View(food);
        }

        // POST: Foods/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await GetOwnFoodAsync(id) == null)
            {
                return NotFound();
            }

            var response = await _client.DeleteAsync($"api/Foods/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound) // 404
            {
                return NotFound();
            }

            if (response.StatusCode == HttpStatusCode.Conflict) // 409 the food has been logged
            {
                // TempData keeps the message alive for one redirect, so the list page can show it
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            }

            return RedirectToAction(nameof(Index)); // 204 No Content
        }

        // Helper: gets a food from the API, but only if it belongs to the logged-in user.
        // Returns null if it does not exist or belongs to somebody else.
        private async Task<FoodDto?> GetOwnFoodAsync(int id)
        {
            var response = await _client.GetAsync($"api/Foods/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var food = await response.Content.ReadFromJsonAsync<FoodDto>();
            if (food == null || food.UserId != UserId)
            {
                return null;
            }

            return food;
        }
    }
}