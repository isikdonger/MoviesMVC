using CORE.Domain;

namespace APP.Domain
{
    // Join entity for the many to many relationship between User and Role.
    public class UserRole : Record
    {
        public int UserId { get; set; } // foreign key property

        public User User { get; set; } // navigation property

        public int RoleId { get; set; } // foreign key property

        public Role Role { get; set; } // navigation property
    }
}
