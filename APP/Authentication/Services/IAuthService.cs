using APP.Authentication.Models;
using CORE.Models;

namespace APP.Authentication.Services
{
    public interface IAuthService
    {
        // Checks the credentials and creates the authentication cookie if they are valid.
        public Task<CommandResponse> Login(LoginRequest request);

        // Removes the authentication cookie.
        public Task Logout();

        // Creates a new active user with the default "User" role.
        public CommandResponse Register(RegisterRequest request);
    }
}
