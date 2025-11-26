using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Collections.Generic;
using paymentManager.Models;
using paymentManager.Services;

namespace paymentManager.Controllers
{
    public class UserRegistrationModel
    {
        public string Email { get; set; } = null!;
        public string password { get; set; } = null!;
        public string firstName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string lastName { get; set; } = null!;
    }

    public class LoginModel
    {
        public string Email { get; set; } = null!;
        public string password { get; set; } = null!;
    }

    public static class IdentityUserEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityUserEndpoints(this IEndpointRouteBuilder app)
        {

            app.MapPost("/signup", CreateUser);
            app.MapPost("/signin", Signin);
            return app;
        }


        [AllowAnonymous]
        private static async Task<IResult> CreateUser(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,

            [FromBody] UserRegistrationModel userRegistrationModel)
        {
            AppUser user = new AppUser()
            {
                UserName = userRegistrationModel.Email,
                Email = userRegistrationModel.Email,
                firstName = userRegistrationModel.firstName,
                lastName = userRegistrationModel.lastName,
                MobileNo = userRegistrationModel.MobileNo
            };

            var result = await userManager.CreateAsync(user, userRegistrationModel.password);

            if (result.Succeeded)
            {

                var defaultRole = "public-user";
                if (!await roleManager.RoleExistsAsync(defaultRole))
                {
                    await roleManager.CreateAsync(new IdentityRole(defaultRole));
                }
                var roleResult = await userManager.AddToRoleAsync(user, defaultRole);
                if (roleResult.Succeeded)
                {
                    return Results.Ok(result);
                }
                else
                {
                    await userManager.DeleteAsync(user);
                    return Results.BadRequest(roleResult);
                }
            }
            else
            {
                return Results.BadRequest(result);
            }
        }


        [AllowAnonymous]
        private static async Task<IResult> Signin(
     UserManager<AppUser> userManager,
     [FromBody] LoginModel loginModel,
     IOptions<AppSettings> appSettings,
     IPasswordResetTokenService tokenService)
        {
            try
            {
                Console.WriteLine($"[DEBUG] 1. Login attempt started for: {loginModel.Email}");

                var user = await userManager.FindByEmailAsync(loginModel.Email);
                if (user == null)
                {
                    Console.WriteLine($"[DEBUG] FAILED: User not found.");
                    return Results.BadRequest(new { message = "Username or password is incorrect." });
                }

                Console.WriteLine($"[DEBUG] 2. User found. Checking password...");
                var isPasswordValid = await userManager.CheckPasswordAsync(user, loginModel.password);
                if (!isPasswordValid)
                {
                    Console.WriteLine($"[DEBUG] FAILED: Invalid password.");
                    return Results.BadRequest(new { message = "Username or password is incorrect." });
                }

                Console.WriteLine($"[DEBUG] 3. Password is valid.");

                // Check for temporary password
                if (loginModel.password == "admin@123" || loginModel.password == "tfsms@123")
                {
                    Console.WriteLine($"[DEBUG] 4a. Temporary password detected. Generating reset token...");
                    var oneTimeToken = await tokenService.GenerateOneTimeToken(user.Id);
                    return Results.Ok(new { forcePasswordChange = true, token = oneTimeToken });
                }

                Console.WriteLine($"[DEBUG] 4b. Normal login. Generating JWT.");

                // This is the most likely place for a crash if configuration is wrong.
                var jwtSecret = appSettings.Value?.JWTSecret;
                if (string.IsNullOrEmpty(jwtSecret))
                {
                    Console.WriteLine("[FATAL ERROR] JWTSecret is NULL or EMPTY in appsettings.json!");
                    return Results.Problem("Server configuration error: JWT Secret is not set.");
                }

                var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
                var roles = await userManager.GetRolesAsync(user);

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("userID", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("firstName", user.firstName ?? ""),
            new Claim("lastName", user.lastName ?? ""),
        };

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(30), // Changed to 30 mins for testing
                    SigningCredentials = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(securityToken);

                Console.WriteLine($"[DEBUG] 5. JWT generated successfully. Login complete.");
                return Results.Ok(new { token });
            }
            catch (Exception ex)
            {
                // This will catch any unexpected crash and log it clearly.
                Console.WriteLine($"[FATAL CRASH] An unexpected exception occurred in the Signin method: {ex.Message}");
                Console.WriteLine($"[STACK TRACE] {ex.StackTrace}");
                return Results.Problem("An error occurred during login.");
            }
        }
    }
}

   

