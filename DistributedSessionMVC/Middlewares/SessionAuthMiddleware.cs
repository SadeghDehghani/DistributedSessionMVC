using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace DistributedSessionMVC.Middlewares
{
    public class SessionAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdInSession = context.Session.GetString("UserId");

                if (string.IsNullOrEmpty(userIdInSession))
                {
                    await context.SignOutAsync(
                        IdentityConstants.ApplicationScheme
                    );

                    context.Response.Redirect("/Account/Login");
                    return;
                }
            }

            await _next(context);
        }
    }

}
