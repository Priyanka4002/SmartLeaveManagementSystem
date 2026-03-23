using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class AccountController : Controller
{
    private readonly IUserService _userService;

    public AccountController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: Register
    public IActionResult Register()
    {
        ViewBag.Roles = _userService.GetRoles()
           .Where(r => r.RoleName != "Admin")
           .ToList();
        return View();
    }

    // POST: Register
    [HttpPost]
    public IActionResult Register(User user)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            ViewBag.ErrorMessage = string.Join(", ", errors);
        }

        if (ModelState.IsValid)
        {
            _userService.CreateUser(user);
            return RedirectToAction("Login");
        }

        ViewBag.Roles = _userService.GetRoles()
            .Where(r => r.RoleName != "Admin")
            .ToList();

        return View(user);
    }

    // GET: Login
    public IActionResult Login()
    {
        return View();
    }

    // POST: Login
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = _userService.GetUsers()
            .FirstOrDefault(u => u.Email == email && u.Password == password);

        if (user == null)
        {
            ViewBag.Message = "Invalid Login";
            return View();
        }



        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role.RoleName),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var claimsIdentity = new ClaimsIdentity(claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        if (user.Role.RoleName == "Admin")
            return RedirectToAction("Dashboard", "Admin");

        if (user.Role.RoleName == "Manager")
            return RedirectToAction("Dashboard", "Manager");

        if (user.Role.RoleName == "Employee")
            return RedirectToAction("Dashboard", "Employee");

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
}