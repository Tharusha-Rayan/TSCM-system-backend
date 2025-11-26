//using System.Security.Claims;
//using Microsoft.AspNetCore.Identity;
//using paymentManager.Models;

//namespace paymentManager.Middleware
//{
//    public class UpdateLastActiveMiddleware
//    {
//        private readonly RequestDelegate _next;

//        // ✅ REMOVED: Do not inject UserManager here
//        public UpdateLastActiveMiddleware(RequestDelegate next)
//        {
//            _next = next;
//        }

//        // ✅ CHANGED: Inject UserManager here instead of the constructor
//        public async Task InvokeAsync(HttpContext context, UserManager<AppUser> userManager)
//        {
//            if (context.User.Identity?.IsAuthenticated == true)
//            {
//                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
//                if (userId != null)
//                {
//                    var user = await userManager.FindByIdAsync(userId);
//                    if (user != null)
//                    {
//                        user.LastActive = DateTime.UtcNow;
//                        await userManager.UpdateAsync(user);
//                    }
//                }
//            }

//            await _next(context);
//        }
//    }
//}