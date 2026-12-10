using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    // The pages for goals. Every action sends requests to the API with HttpClient
    [RequireLogin]
    public class GoalsController : Controller
    {
        private readonly HttpClient _client;

        public GoalsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        private int UserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: Goals (the current goal and the history)
        public async Task<IActionResult> Index()
        {
            var vm = new GoalsViewModel();

            try
            {
                // A 404 here just means "no active goal yet", so we use GetAsync and check the status
                var activeResponse = await _client.GetAsync($"api/Goals/active?userId={UserId}");
                if (activeResponse.IsSuccessStatusCode)
                {
                    vm.Active = await activeResponse.Content.ReadFromJsonAsync<GoalDto>();
                }

                vm.History = await _client.GetFromJsonAsync<List<GoalDto>>($"api/Goals?userId={UserId}")
                             ?? new List<GoalDto>();
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Could not load your goals. Is the API running?";
            }

            return View(vm);
        }

        // GET: Goals/Create (the calculator form)
        public IActionResult Create()
        {
            return View(new GoalFormViewModel());
        }

        // POST: Goals/Create
        // The form has two buttons. "mode" says which one was clicked: "calculate" or "save".
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoalFormViewModel vm, string mode)
        {
            bool isMaintenance = vm.Type == GoalType.Maintenance;

            // A maintenance goal has no target weight and no time period.
            // For the other goal types both are needed.
            if (!isMaintenance)
            {
                if (vm.TargetWeightLbs == null)
                {
                    ModelState.AddModelError(nameof(vm.TargetWeightLbs), "Target weight is required for this goal type.");
                }

                if (vm.WeeksToReach == null || vm.WeeksToReach < 1)
                {
                    ModelState.AddModelError(nameof(vm.WeeksToReach), "Weeks to reach the goal must be at least 1.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Map ViewModel → DTO. The enums are sent as their names, like "Deficit".
            var dto = new CreateGoalDto
            {
                UserId = UserId,
                Type = vm.Type.ToString(),
                Sex = vm.Sex.ToString(),
                Age = vm.Age ?? 0,
                HeightCm = vm.HeightCm ?? 0,
                ActivityLevel = vm.ActivityLevel.ToString(),
                CurrentWeightLbs = vm.CurrentWeightLbs ?? 0,
                TargetWeightLbs = isMaintenance ? (vm.CurrentWeightLbs ?? 0) : (vm.TargetWeightLbs ?? 0),
                WeeksToReach = isMaintenance ? 0 : (vm.WeeksToReach ?? 0)
            };

            // "Save" goes to the save endpoint, "Calculate" goes to the calculator (which saves nothing)
            bool isSave = mode == "save";
            string url = isSave ? "api/Goals" : "api/Goals/calculate";

            try
            {
                var response = await _client.PostAsJsonAsync(url, dto);

                if (response.IsSuccessStatusCode) // 201 Created (save) or 200 OK (calculate)
                {
                    if (isSave)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    // Show the plan on the same page, under the form
                    vm.Plan = await response.Content.ReadFromJsonAsync<GoalPlanDto>();
                    return View(vm);
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest) // 400 a business rule failed
                {
                    // For example "That is too fast to lose weight safely..."
                    ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while working out your goal.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // POST: Goals/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Make sure the goal really belongs to the logged-in user before deleting it
            var getResponse = await _client.GetAsync($"api/Goals/{id}");
            if (!getResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var goal = await getResponse.Content.ReadFromJsonAsync<GoalDto>();
            if (goal == null || goal.UserId != UserId)
            {
                return NotFound();
            }

            await _client.DeleteAsync($"api/Goals/{id}"); // 204 No Content
            return RedirectToAction(nameof(Index));
        }
    }
}