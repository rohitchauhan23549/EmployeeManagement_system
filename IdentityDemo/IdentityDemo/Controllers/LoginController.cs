using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IdentityDemo.Models;
using IdentityDemo.ViewModels;

namespace IdentityDemo.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<Users> usersManager;
        private readonly SignInManager<Users> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public LoginController(
            UserManager<Users> usersManager,
            SignInManager<Users> signInManager,
            RoleManager<IdentityRole> roleManager
            )
        {
            this.usersManager = usersManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ✅ Register POST
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Users user = new Users()
            {
                Name = model.Name,
                Email = model.Email,
                UserName = model.Email
            };

            var result = await usersManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // ✅ Role create if not exist
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!await roleManager.RoleExistsAsync("User"))
                {
                    await roleManager.CreateAsync(new IdentityRole("User"));
                }

                // ✅ Default role assign
                await usersManager.AddToRoleAsync(user, "User");

                TempData["Success"] = "Register Successfully!";
                return RedirectToAction("Login");
            }

            foreach (var err in result.Errors)
            {
                ModelState.AddModelError("", err.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ✅ Login POST
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                false
            );

            if (result.Succeeded)
            {
                TempData["Success"] = "Login Successfully!";
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid Email or Password!");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
