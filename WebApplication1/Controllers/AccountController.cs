using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Enum;
using PropAi.Models;
using PropAi.ViewModels.Account;

namespace PropAi.Controllers
{
    public class AccountController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public AccountController(
            SignInManager<User> signInManager,
            UserManager<User> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Account/Register
        // ─────────────────────────────────────────
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            // Already logged in — send them to their home page
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToRolePage();

            return View();
        }

        // ─────────────────────────────────────────
        // POST /Account/Register
        // ─────────────────────────────────────────
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new User
            {
                UserName = vm.Email,
                Email = vm.Email,
                FullName = vm.FullName,
                Role = vm.Role
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, vm.Role.ToString());
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Redirect each role to their own page
                if (vm.Role == UserRole.Buyer)
                    return RedirectToAction("Index", "Property");
                else if (vm.Role == UserRole.Seller)
                    return RedirectToAction("MyListings", "Property");
                else if (vm.Role == UserRole.Broker)
                    return RedirectToAction("Index", "Broker");
                else if (vm.Role == UserRole.DeveloperCompany)
                    return RedirectToAction("Index", "DeveloperCompany");

                return RedirectToAction("Index", "Property");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Account/Login
        // ─────────────────────────────────────────
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // Already logged in — send them to their home page
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToRolePage();

            return View();
        }

        // ─────────────────────────────────────────
        // POST /Account/Login
        // ─────────────────────────────────────────
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl)
        {
            if (!ModelState.IsValid) return View(vm);

            var result = await _signInManager.PasswordSignInAsync(
                vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // Handle returnUrl first
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // Redirect each role to their own page
                var user = await _userManager.FindByEmailAsync(vm.Email);

                if (await _userManager.IsInRoleAsync(user, "Buyer"))
                    return RedirectToAction("Index", "Property");
                else if (await _userManager.IsInRoleAsync(user, "Seller"))
                    return RedirectToAction("MyListings", "Property");
                else if (await _userManager.IsInRoleAsync(user, "Broker"))
                    return RedirectToAction("Index", "Broker");
                else if (await _userManager.IsInRoleAsync(user, "DeveloperCompany"))
                    return RedirectToAction("Index", "DeveloperCompany");

                return RedirectToAction("Index", "Property");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Account/Logout
        // ─────────────────────────────────────────
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // ─────────────────────────────────────────
        // GET /Account/AccessDenied
        // ─────────────────────────────────────────
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ─────────────────────────────────────────
        // Helper — redirect user to their role home
        // ─────────────────────────────────────────
        private IActionResult RedirectToRolePage()
        {
            if (User.IsInRole("Seller"))
                return RedirectToAction("MyListings", "Property");
            if (User.IsInRole("Broker"))
                return RedirectToAction("Index", "Broker");
            if (User.IsInRole("DeveloperCompany"))
                return RedirectToAction("Index", "DeveloperCompany");

            // Buyer or anything else
            return RedirectToAction("Index", "Property");
        }
    }
}