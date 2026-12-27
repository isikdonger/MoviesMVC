using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class RoleService : DbService<Role>, IService<RoleRequest, RoleResponse>
    {
        public RoleService(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Role> DbQuery()
        {
            return base.DbQuery()
                .Include(role => role.UserRoles)
                .OrderBy(role => role.Name);
        }

        // Authorization depends on the names of these roles,
        // therefore they can't be renamed or deleted.
        private static bool IsBuiltIn(Role role)
            => role.Name == RoleNames.Admin || role.Name == RoleNames.User;

        public IQueryable<RoleResponse> Query()
        {
            return DbQuery().Select(role => new RoleResponse
            {
                Id = role.Id,
                Name = role.Name
            });
        }

        public RoleRequest Edit(int id)
        {
            var roleEntity = DbSingle(id);

            if (roleEntity is null)
                return null;

            return new RoleRequest
            {
                Id = roleEntity.Id,
                Name = roleEntity.Name
            };
        }

        public CommandResponse Add(RoleRequest request)
        {
            var name = request.Name.Trim();

            if (DbQuery().Any(role => role.Name == name))
                return Error($"\"{name}\" role exists!");

            var roleEntity = new Role { Name = name };
            DbAdd(roleEntity);

            return Success(roleEntity.Id, $"\"{name}\" role created successfully.");
        }

        public CommandResponse Update(RoleRequest request)
        {
            var name = request.Name.Trim();

            if (DbQuery().Any(role => role.Id != request.Id && role.Name == name))
                return Error($"\"{name}\" role exists!");

            var roleEntity = DbSingle(request.Id);
            if (roleEntity is null)
                return Error("Role not found!");

            if (IsBuiltIn(roleEntity) && roleEntity.Name != name)
                return Error($"\"{roleEntity.Name}\" role can't be renamed!");

            roleEntity.Name = name;
            DbUpdate(roleEntity);

            return Success(roleEntity.Id, $"\"{name}\" role updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var roleEntity = DbSingle(id);
            if (roleEntity is null)
                return Error("Role not found!");

            if (IsBuiltIn(roleEntity))
                return Error($"\"{roleEntity.Name}\" role can't be deleted!");

            if (roleEntity.UserRoles.Any())
                return Error("Role can't be deleted because it has associated users!");

            DbRemove(roleEntity);

            return Success(roleEntity.Id, $"\"{roleEntity.Name}\" role deleted successfully.");
        }
    }
}
