using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using paymentManager.Models;
using paymentManager.Services;

namespace paymentManager.Controllers
{
    public class SetPasswordModel
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

    public class ForgotPasswordModel
    {
        public string Email { get; set; } = null!;
    }


    public static class PasswordResetEndpoints
    {
        public static IEndpointRouteBuilder MapPasswordResetEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/set-password", SetNewPassword);
            app.MapPost("/forgot-password", ForgotPassword);
            return app;
        }

        [AllowAnonymous]
        private static async Task<IResult> SetNewPassword(
            UserManager<AppUser> userManager,
            [FromBody] SetPasswordModel model,
            IPasswordResetTokenService tokenService)
        {
            // 1. Validate the token
            var tokenRecord = await tokenService.ValidateToken(model.Token);
            if (tokenRecord == null)
            {
                return Results.BadRequest(new { message = "Invalid or expired token." });
            }

            // 2. Get the user
            var user = await userManager.FindByIdAsync(tokenRecord.UserId);
            if (user == null)
            {
                return Results.NotFound(new { message = "User not found for this token." });
            }

            // 3. Reset the password
            // Identity's built-in password reset token is different from our one-time token.
            // We need to remove the old password hash and add a new one.
            var removePasswordResult = await userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                return Results.BadRequest(removePasswordResult.Errors);
            }

            var addPasswordResult = await userManager.AddPasswordAsync(user, model.NewPassword);
            if (!addPasswordResult.Succeeded)
            {
                return Results.BadRequest(addPasswordResult.Errors);
            }

            // 4. Invalidate the token
            await tokenService.InvalidateToken(model.Token);

            return Results.Ok(new { message = "Password set successfully. You can now log in." });
        }

        [AllowAnonymous]
        private static async Task<IResult> ForgotPassword(
           UserManager<AppUser> userManager,
           [FromBody] ForgotPasswordModel model,
           IEmailService emailService,
           IPasswordResetTokenService tokenService)
        {
            var user = await userManager.FindByEmailAsync(model.Email);

            // ❗ IMPORTANT SECURITY NOTE:
            // Do NOT reveal if a user was found or not.
            // Always return a generic success message to prevent "email enumeration" attacks.
            if (user != null)
            {
                // User exists, so generate a token and send the email.
                var token = await tokenService.GenerateOneTimeToken(user.Id);
                var resetLink = $"http://localhost:4200/set-password?token={token}";
                await emailService.SendPasswordResetLinkAsync(user.Email, resetLink);
            }

            // Return the same success message whether the user was found or not.
            return Results.Ok(new { message = "If an account with that email exists, a password reset link has been sent." });
        }

    }
}
