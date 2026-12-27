using APP.Authentication.Models;
using APP.Domain;
using CORE.Authentication.Services;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Authentication.Services
{
    public class AuthService : DbService<User>, IAuthService
    {
        private readonly DbContext _db; // to query the default role while registering

        private readonly ICookieAuthService _cookieAuthService;

        public AuthService(DbContext db, ICookieAuthService cookieAuthService) : base(db)
        {
            _db = db;
            _cookieAuthService = cookieAuthService;
        }

        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery()
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role);
        }

        public async Task<CommandResponse> Login(LoginRequest request)
        {
            var userName = request.UserName.Trim();

            var userEntity = DbSingle(user => user.UserName == userName &&
                user.Password == request.Password && user.IsActive);

            // Same message is used for all cases so that it isn't revealed
            // whether the user name exists.
            if (userEntity is null)
                return Error("Invalid user name or password!");

            await _cookieAuthService.SignIn(userEntity.Id, userEntity.UserName,
                userEntity.UserRoles.Select(userRole => userRole.Role.Name));

            return Success(userEntity.Id, "User logged in successfully.");
        }

        public async Task Logout()
        {
            await _cookieAuthService.SignOut();
        }

        public CommandResponse Register(RegisterRequest request)
        {
            var userName = request.UserName.Trim();

            if (DbQuery().Any(user => user.UserName == userName))
                return Error("User with the same user name exists!");

            // Role is found by name instead of a constant id value.
            var defaultRole = _db.Set<Role>().AsNoTracking()
                .SingleOrDefault(role => role.Name == RoleNames.User);
            if (defaultRole is null)
                return Error($"\"{RoleNames.User}\" role not found!");

            var userEntity = new User
            {
                UserName = userName,
                Password = request.Password,
                RegistrationDate = DateTime.Now,
                IsActive = true,
                RoleIds = [defaultRole.Id]
            };
            DbAdd(userEntity);

            return Success(userEntity.Id, "User registered successfully, you can log in now.");
        }
    }
}
