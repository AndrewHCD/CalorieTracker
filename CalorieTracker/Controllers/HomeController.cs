using System.Diagnostics;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _client;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        // GET: Home (the dashboard). An optional ?date=2026-12-09 shows another day.
        [RequireLogin]
        public async Task<IActionResult> Index(DateTime? date)
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            // If no date is given, show today
            DateTime day = date?.Date ?? DateTime.Today;
            string dateText = day.ToString("yyyy-MM-dd");

            var vm = new DashboardViewModel { Date = day };

            try
            {
                // Three calls to the API: the day's totals, the day's foods, and the past week
                var summary = await _client.GetFromJsonAsync<DailySummaryDto>(
                    $"api/FoodLogs/summary?userId={userId}&date={dateText}");
                var logs = await _client.GetFromJsonAsync<List<FoodLogDto>>(
                    $"api/FoodLogs?userId={userId}&date={dateText}");
                var week = await _client.GetFromJsonAsync<List<DailySummaryDto>>(
                    $"api/FoodLogs/week?userId={userId}");

                vm.Summary = summary ?? new DailySummaryDto();
                vm.Logs = logs ?? new List<FoodLogDto>();
                vm.Week = week ?? new List<DailySummaryDto>();

                // A 404 just means "no active goal", so we check the status instead of throwing
                var goalResponse = await _client.GetAsync($"api/Goals/active?userId={userId}");
                if (goalResponse.IsSuccessStatusCode)
                {
                    vm.ActiveGoal = await goalResponse.Content.ReadFromJsonAsync<GoalDto>();
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Could not load your dashboard. Is the API running?";
            }

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}