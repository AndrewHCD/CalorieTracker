using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CalorieTracker.Filters
{
    // Put [RequireLogin] on a controller or an action to make it for logged-in users only
    // It runs before the actual action and if there is no user id in the session,
    // it sends the visitor to the login page instead of running the action of getting past the login 
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int? userId = context.HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}