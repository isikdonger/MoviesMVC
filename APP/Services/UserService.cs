using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class UserService : DbService<User>, IService<UserRequest, UserResponse>
    {
        public UserService(DbContext db) : base(db)
        {
        }

        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery()
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                .OrderBy(user => user.UserName);
        }

        // Whether there is another active admin than the user with the given id,
        // checked to prevent the application from being left without an admin.
        private bool AnotherAdminExists(int id)
            => DbQuery().Any(user => user.Id != id && user.IsActive &&
                user.UserRoles.Any(userRole => userRole.Role.Name == RoleNames.Admin));

        private static bool IsActiveAdmin(User user)
            => user.IsActive && user.UserRoles.Any(userRole => userRole.Role.Name == RoleNames.Admin);

        public IQueryable<UserResponse> Query()
        {
            return DbQuery().Select(user => new UserResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                RegistrationDate = user.RegistrationDate,
                IsActive = user.IsActive,

                RegistrationDateR = user.RegistrationDate.ToString("MM/dd/yyyy HH:mm"),
                IsActiveR = user.IsActive ? "Yes" : "No",
                RoleNamesR = string.Join(", ",
                    user.UserRoles.Select(userRole => userRole.Role.Name))
            });
        }

        public UserRequest Edit(int id)
        {
            var userEntity = DbSingle(id);

            if (userEntity is null)
                return null;

            return new UserRequest // current password is not returned
            {
                Id = userEntity.Id,
                UserName = userEntity.UserName,
                IsActive = userEntity.IsActive,
                RoleIds = userEntity.RoleIds
            };
        }

        public CommandResponse Add(UserRequest request)
        {
            var userName = request.UserName.Trim();

            if (string.IsNullOrWhiteSpace(request.Password))
                return Error("Password is required!");

            if (DbQuery().Any(user => user.UserName == userName))
                return Error("User with the same user name exists!");

            var userEntity = new User
            {
                UserName = userName,
                Password = request.Password,
                RegistrationDate = DateTime.Now,
                IsActive = request.IsActive,
                RoleIds = request.RoleIds.Distinct().ToList()
            };
            DbAdd(userEntity);

            return Success(userEntity.Id, "User created successfully.");
        }

        public CommandResponse Update(UserRequest request)
        {
            var userName = request.UserName.Trim();

            if (DbQuery().Any(user => user.Id != request.Id && user.UserName == userName))
                return Error("User with the same user name exists!");

            var userEntity = DbSingle(request.Id);
            if (userEntity is null)
                return Error("User not found!");

            var adminRoleId = userEntity.UserRoles
                .FirstOrDefault(userRole => userRole.Role.Name == RoleNames.Admin)?.RoleId;
            var staysActiveAdmin = request.IsActive && adminRoleId.HasValue &&
                request.RoleIds.Contains(adminRoleId.Value);
            if (IsActiveAdmin(userEntity) && !staysActiveAdmin && !AnotherAdminExists(userEntity.Id))
                return Error("The last active admin can't be deactivated or removed from the Admin role!");

            userEntity.UserName = userName;
            if (!string.IsNullOrWhiteSpace(request.Password))
                userEntity.Password = request.Password;
            userEntity.IsActive = request.IsActive;

            DbRemove(userEntity.UserRoles);
            userEntity.RoleIds = request.RoleIds.Distinct().ToList();
            DbUpdate(userEntity);

            return Success(userEntity.Id, "User updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var userEntity = DbSingle(id);
            if (userEntity is null)
                return Error("User not found!");

            if (IsActiveAdmin(userEntity) && !AnotherAdminExists(userEntity.Id))
                return Error("The last active admin can't be deleted!");

            DbRemove(userEntity.UserRoles);
            DbRemove(userEntity);

            return Success(userEntity.Id, "User deleted successfully.");
        }
    }
}
