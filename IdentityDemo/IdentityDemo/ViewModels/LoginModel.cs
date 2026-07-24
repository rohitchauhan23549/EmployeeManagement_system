using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityDemo.ViewModels
{
    public class LoginModel
    {
        [EmailAddress(ErrorMessage ="Please Enter Correct Email Address ")]
        [DisplayName("Email Id")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter Password")]
        [DisplayName("Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DisplayName("RememberMe")]
        public bool RememberMe { get; set; }
    }
}
