using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APP.Authentication.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "{0} must be minimum {2} maximum {1} characters!")]
        [DisplayName("User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "{0} must be minimum {2} maximum {1} characters!")]
        public string Password { get; set; }

        // Address that the user wanted to visit before being redirected to login.
        public string ReturnUrl { get; set; }
    }
}
