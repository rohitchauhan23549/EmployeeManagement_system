using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityDemo.ViewModels
{
    public class RegisterModel
    {
        [Required(ErrorMessage ="Please Enter Name ")]
        [DisplayName("Name")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Please Enter Correct Email Id ")]
        [DisplayName("Email")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Please Enter Correct Password")]
        [StringLength(8,MinimumLength =5)]
        [DataType(DataType.Password)]
        [DisplayName("Password")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Please Enter Correct Confirm Password")]
        [StringLength(8, MinimumLength = 5)]
        [DataType(DataType.Password)]
        [DisplayName("Confirm password")]
        public string ConfirmPassword { get; set; }
    }
}
