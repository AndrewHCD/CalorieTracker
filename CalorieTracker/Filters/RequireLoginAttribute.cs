using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CalorieTracker.Filters
{
    // Put [RequireLogin] on a controller or an action to make it for logged-in users only
    // It runs before the actual action and if there is no user id in the session,
    // it sends the visitor to the login page instead of running the action of getting past the login 
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        // Set to false on the profile page itself, so a new user can reach it before the profile is filled in
        public bool RequireProfile { get; set; } = true;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // A logged-in user whose profile is not filled in yet can only see the profile page
            bool profileComplete = context.HttpContext.Session.GetInt32("ProfileComplete") == 1;
            if (RequireProfile && !profileComplete && context.HttpContext.Session.GetInt32("UserId") != null)
            {
                context.Result = new RedirectToActionResult("Index", "Profile", null);
                return;
            }

            int? userId = context.HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}