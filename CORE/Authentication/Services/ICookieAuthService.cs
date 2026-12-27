namespace CORE.Authentication.Services
{
    // Defines methods for handling cookie-based authentication operations.
    public interface ICookieAuthService
    {
        // Id of the authenticated user, 0 if the user is not authenticated.
        public int UserId { get; }

        // Signs in a user by creating an authentication cookie that contains
        // the user's id, user name and role names as claims.
        // expiration: optional expiration time of the cookie, if not given
        // the ExpireTimeSpan configuration in Program.cs is used.
        // isPersistent: whether the cookie persists after the browser is closed.
        public Task SignIn(int userId, string userName, IEnumerable<string> userRoleNames,
            DateTime? expiration = default, bool isPersistent = true);

        // Signs out the current user by removing the authentication cookie.
        public Task SignOut();
    }
}
