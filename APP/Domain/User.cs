using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP.Domain
{
    // Application user, used for authentication and authorization.
    public class User : Record
    {
        [Required, StringLength(30)]
        public string UserName { get; set; }

        [Required, StringLength(15)]
        public string Password { get; set; }

        public DateTime RegistrationDate { get; set; }

        public bool IsActive { get; set; } // inactive users can't log in

        public List<UserRole> UserRoles { get; set; } = new(); // navigation property

        [NotMapped]
        public List<int> RoleIds
        {
            get => UserRoles.Select(userRole => userRole.RoleId).ToList();
            set => UserRoles = value.Select(roleId => new UserRole { RoleId = roleId }).ToList();
        }
    }
}
