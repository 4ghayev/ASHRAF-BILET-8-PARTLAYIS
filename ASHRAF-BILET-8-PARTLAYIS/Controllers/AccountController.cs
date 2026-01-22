using ASHRAF_BILET_8_PARTLAYIS.Migrations;
using ASHRAF_BILET_8_PARTLAYIS.Models;
using ASHRAF_BILET_8_PARTLAYIS.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace ASHRAF_BILET_8_PARTLAYIS.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
      
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM Login, string ReturnUrl)
        {
            AppUser user;
            if (Login.UsernameOrEmail.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(Login.UsernameOrEmail);
            }
            else
            {
                user = await _userManager.FindByNameAsync(Login.UsernameOrEmail);
            }
            if (user == null)
            {
                ModelState.AddModelError("", "Login ve ya parol yalnisdir");
                return View(Login);
            }
            var result = await
            _signInManager.PasswordSignInAsync(user, Login.Password, Login.RememberMe, true);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Login ve ya parol yalnisdir");
                return View(Login);
            }
            if (ReturnUrl != null) return LocalRedirect(ReturnUrl);
            return RedirectToAction("Index", "Team", new
            {
                area = "admin"
            });
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM register)
        {
            if (!ModelState.IsValid) return View();
            AppUser newUser = new AppUser
            {
                Email = register.Email,
                UserName = register.Username
            };
            IdentityResult result = await _userManager.CreateAsync(newUser, register.Password);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return RedirectToAction("SignIn");
        }
        public async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(SignIn));
        }
    }
}
    
