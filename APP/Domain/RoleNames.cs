namespace APP.Domain
{
    // Names of the roles that the application's authorization depends on.
    // Constants are used so that they can be written in attributes such as
    // [Authorize(Roles = RoleNames.Admin)].
    public static class RoleNames
    {
        public const string Admin = "Admin";

        public const string User = "User"; // default role of the registered users
    }
}
