using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    // Password is not included so that it is never sent to the views.
    public class UserResponse : Record
    {
        [DisplayName("User Name")]
        public string UserName { get; set; }

        public DateTime RegistrationDate { get; set; }

        public bool IsActive { get; set; }

        [DisplayName("Registration Date")]
        public string RegistrationDateR { get; set; }

        [DisplayName("Active")]
        public string IsActiveR { get; set; }

        [DisplayName("Roles")]
        public string RoleNamesR { get; set; }
    }
}
