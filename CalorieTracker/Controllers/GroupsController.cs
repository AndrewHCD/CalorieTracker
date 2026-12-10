using System.Net;
using CalorieTracker.Filters;
using CalorieTracker.Models;
using CalorieTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CalorieTracker.Controllers
{
    // The pages for groups. Every action sends requests to the API with HttpClient
    // The API checks who is allowed to do what (members only, owner only), and this
    // controller shows the APIs messages when it says no
    [RequireLogin]
    public class GroupsController : Controller
    {
        private readonly HttpClient _client;

        public GroupsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CalorieTrackerAPI");
        }

        private int UserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: Groups (the groups this user belongs to)
        public async Task<IActionResult> Index()
        {
            try
            {
                var groups = await _client.GetFromJsonAsync<List<GroupDto>>($"api/Groups?userId={UserId}");
                return View(groups ?? new List<GroupDto>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Could not load your groups. Is the API running?";
                return View(new List<GroupDto>());
            }
        }

        // GET: Groups/Create
        public IActionResult Create()
        {
            return View(new CreateGroupViewModel());
        }

        // POST: Groups/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGroupViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = new CreateGroupDto
            {
                UserId = UserId,
                Name = vm.Name
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/Groups", dto);

                if (response.IsSuccessStatusCode) // 201 Created
                {
                    // Go straight to the new group's page
                    var group = await response.Content.ReadFromJsonAsync<GroupDto>();
                    return RedirectToAction(nameof(Details), new { id = group!.Id });
                }
                else if (response.StatusCode == HttpStatusCode.Conflict) // 409 duplicate name
                {
                    ModelState.AddModelError("Name", await response.Content.ReadAsStringAsync());
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest) // 400
                {
                    ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while creating the group.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // GET: Groups/Join
        public IActionResult Join()
        {
            return View(new JoinGroupViewModel());
        }

        // POST: Groups/Join
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(JoinGroupViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = new JoinGroupDto
            {
                UserId = UserId,
                InviteCode = vm.InviteCode
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/Groups/join", dto);

                if (response.IsSuccessStatusCode) // 200 OK
                {
                    var group = await response.Content.ReadFromJsonAsync<GroupDto>();
                    return RedirectToAction(nameof(Details), new { id = group!.Id });
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest // 400 the invite code is not valid
                         || response.StatusCode == HttpStatusCode.Conflict) // 409 already a member
                {
                    // Show the API's own message next to the code field
                    ModelState.AddModelError("InviteCode", await response.Content.ReadAsStringAsync());
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while joining the group.");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the API. Is it running?");
            }

            return View(vm);
        }

        // GET: Groups/Details/5?date=2026-12-09 (the group page)
        public async Task<IActionResult> Details(int id, DateTime? date)
        {
            // If no date is given, show today
            DateTime day = date?.Date ?? DateTime.Today;
            string dateText = day.ToString("yyyy-MM-dd");

            try
            {
                var groupResponse = await _client.GetAsync($"api/Groups/{id}?userId={UserId}");

                if (groupResponse.StatusCode == HttpStatusCode.NotFound) // 404
                {
                    return NotFound();
                }

                if (!groupResponse.IsSuccessStatusCode) // 403 you are not a member (or something else went wrong)
                {
                    TempData["Error"] = groupResponse.StatusCode == HttpStatusCode.Forbidden
                        ? await groupResponse.Content.ReadAsStringAsync()
                        : "Could not load the group.";
                    return RedirectToAction(nameof(Index));
                }

                var group = await groupResponse.Content.ReadFromJsonAsync<GroupDto>();

                // What every member ate that day
                var members = await _client.GetFromJsonAsync<List<MemberIntakeDto>>(
                    $"api/Groups/{id}/intake?userId={UserId}&date={dateText}");

                var vm = new GroupDetailsViewModel
                {
                    Group = group!,
                    Date = day,
                    Members = members ?? new List<MemberIntakeDto>(),
                    CurrentUserId = UserId,
                    IsOwner = group!.OwnerId == UserId
                };

                return View(vm);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Could not load the group. Is the API running?";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Groups/RemoveMember/5?memberUserId=2 (the owner removes a member)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMember(int id, int memberUserId, DateTime? date)
        {
            var response = await _client.DeleteAsync($"api/Groups/{id}/members/{memberUserId}?userId={UserId}");

            if (response.StatusCode == HttpStatusCode.NotFound) // 404
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode) // 403 not the owner, or 409 the owner can't be removed
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            }

            // Go back to the same day on the group page
            return RedirectToAction(nameof(Details), new { id, date = date?.ToString("yyyy-MM-dd") });
        }

        // POST: Groups/MakePrimary/5 (the group whose members show in the dashboard menu)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakePrimary(int id)
        {
            var response = await _client.PutAsync($"api/Groups/{id}/primary?userId={UserId}", null);

            if (response.StatusCode == HttpStatusCode.NotFound) // 404
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode) // 403 you are not a member
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            }

            return RedirectToAction(nameof(Index)); // 204 No Content
        }

        // POST: Groups/Leave/5 (a member leaves the group)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave(int id)
        {
            // Leaving is the same API call as being removed, with the user removing themselves
            var response = await _client.DeleteAsync($"api/Groups/{id}/members/{UserId}?userId={UserId}");

            if (response.IsSuccessStatusCode) // 204 No Content
            {
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.NotFound) // 404
            {
                return NotFound();
            }

            // 409 the owner can't leave
            TempData["Error"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Groups/Delete/5 (the owner deletes the group)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"api/Groups/{id}?userId={UserId}");

            if (response.IsSuccessStatusCode) // 204 No Content
            {
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.NotFound) // 404
            {
                return NotFound();
            }

            // 403 only the owner can delete the group
            TempData["Error"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}