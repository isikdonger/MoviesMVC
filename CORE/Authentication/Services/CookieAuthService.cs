using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CORE.Authentication.Services
{
    // Provides cookie-based authentication by using the current HTTP context.
    public class CookieAuthService : ICookieAuthService
    {
        // HttpContext can't be reached directly outside the controllers,
        // therefore IHttpContextAccessor is injected.
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieAuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Convert.ToInt32 returns 0 for null, which means there is no authenticated user.
        public int UserId => Convert.ToInt32(
            _httpContextAccessor.HttpContext?.User.FindFirstValue("Id"));

        public async Task SignIn(int userId, string userName, IEnumerable<string> userRoleNames,
            DateTime? expiration = default, bool isPersistent = true)
        {
            // Claims are the user data stored encrypted in the authentication cookie.
            // Never store critical data such as password in the claims.
            var claims = new List<Claim>
            {
                new Claim("Id", userId.ToString()),
                new Claim(ClaimTypes.Name, userName)
            };
            foreach (var userRoleName in userRoleNames)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRoleName));
            }

            var identity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authenticationProperties = new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = expiration.HasValue
                    ? DateTime.SpecifyKind(expiration.Value, DateTimeKind.Utc)
                    : null
            };

            await _httpContextAccessor.HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal,
                authenticationProperties);
        }

        public async Task SignOut()
        {
            await _httpContextAccessor.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
