using Microsoft.AspNetCore.Identity;

namespace IdentityDemo.Models
{
    public class Users:IdentityUser
    {
       public string Name { get; set; }
    }
}
