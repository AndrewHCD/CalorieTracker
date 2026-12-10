using System.Diagnostics;
using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _client;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            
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

            var vm = new DashboardViewModel
            {
                Date = day,
                DashboardName = HttpContext.Session.GetString("UserName") ?? string.Empty,
                CurrentUserId = userId
            };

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

            // Fill in the names for the dropdown next to the title
            await LoadGroupMembersAsync(vm, userId);

            return View(vm);
        }
        

        // GET: Home/Member?groupId=3&memberId=7&date=2026-12-09
        // Another group members dashboard. It is read only: the view hides logging, deleting and goal setting.
        [RequireLogin]
        public async Task<IActionResult> Member(int groupId, int memberId, DateTime? date)
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            // Your own dashboard is just the normal dashboard
            if (memberId == userId)
            {
                return RedirectToAction(nameof(Index), new { date = date?.ToString("yyyy-MM-dd") });
            }

            DateTime day = date?.Date ?? DateTime.Today;
            string dateText = day.ToString("yyyy-MM-dd");

            try
            {
                // The API checks that both of you are in this group
                var response = await _client.GetAsync(
                    $"api/Groups/{groupId}/members/{memberId}/dashboard?userId={userId}&date={dateText}");

                if (response.StatusCode == HttpStatusCode.NotFound) // 404
                {
                    return NotFound();
                }

                if (!response.IsSuccessStatusCode) // 403 you are not in this group
                {
                    TempData["Error"] = await response.Content.ReadAsStringAsync();
                    return RedirectToAction(nameof(Index));
                }

                var dashboard = await response.Content.ReadFromJsonAsync<MemberDashboardDto>();
                var members = await _client.GetFromJsonAsync<List<GroupMemberDto>>(
                    $"api/Groups/{groupId}/members?userId={userId}");

                // Build the same ViewModel the normal dashboard uses, but marked read only.
                // Only the goal type and the protein target are shared, so that is all we fill in.
                var vm = new DashboardViewModel
                {
                    Date = day,
                    DashboardName = dashboard!.Name,
                    IsReadOnly = true,
                    CurrentUserId = userId,
                    GroupId = groupId,
                    MemberUserId = memberId,
                    Summary = dashboard.Summary,
                    Logs = dashboard.Logs,
                    Week = dashboard.Week,
                    ActiveGoal = dashboard.GoalType == null ? null : new GoalDto
                    {
                        Type = dashboard.GoalType,
                        TargetProtein = dashboard.TargetProtein ?? 0
                    },
                    GroupMembers = members ?? new List<GroupMemberDto>()
                };

                return View("Index", vm);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Could not load the dashboard. Is the API running?";
                return RedirectToAction(nameof(Index));
            }
        }

        // Helper: fills in the names for the dashboard dropdown, using the user's primary group.
        // If the user has no group, the list stays empty and the dropdown is not shown.
        private async Task LoadGroupMembersAsync(DashboardViewModel vm, int userId)
        {
            try
            {
                // A 404 just means "no groups yet", so we check the status instead of throwing
                var groupResponse = await _client.GetAsync($"api/Groups/primary?userId={userId}");
                if (!groupResponse.IsSuccessStatusCode)
                {
                    return;
                }

                var group = await groupResponse.Content.ReadFromJsonAsync<GroupDto>();
                if (group == null)
                {
                    return;
                }

                vm.GroupId = group.Id;
                vm.GroupMembers = await _client.GetFromJsonAsync<List<GroupMemberDto>>(
                    $"api/Groups/{group.Id}/members?userId={userId}") ?? new List<GroupMemberDto>();
            }
            catch (HttpRequestException)
            {
                // The dashboard still works without the dropdown, so this error is ignored
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}