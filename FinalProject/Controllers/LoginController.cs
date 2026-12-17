using System.Diagnostics;
using FinalProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class LoginController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LoginController(UserManager<ApplicationUser> userManager, 
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }
    
    // GET: Login form
    [HttpGet]
    public IActionResult Index()
    {
        // Check if our login cookie is not expired
        if (User.Identity?.IsAuthenticated ?? false)
        {
            return RedirectToAction("Index", "Store"); // Success
        }
        // prompt for login
        return View("LoginView");
    }

    
    // POST: Process login
    [HttpPost]
    public async Task<IActionResult> Login([Bind("Username,Password")] UserLogin userLogin)
    {
        // Validation for user login
        if (!ModelState.IsValid)
        {
            return View("LoginView");
        }

        var result = await _signInManager.PasswordSignInAsync(userLogin.Username, userLogin.Password, true, false);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Store");
        }
        
        ViewBag.Error = "Invalid username or password";
        return View("LoginView"); // Fail
    }

    [HttpGet]
    public IActionResult GoToRegistrationView()
    {
        return View("RegistrationPage");
    }

    [HttpPost]
    public async Task<IActionResult> Register([Bind] UserRegistration registration)
    {
        if (!ModelState.IsValid)
        {
            return View("RegistrationPage");
        }

        ApplicationUser applicationUser = new ApplicationUser()
        {
            UserName = registration.Username,
            FirstName = registration.FirstName,
            LastName = registration.LastName,
        };
        
        // Register user and then sign in user
        var creationResult = await _userManager.CreateAsync(applicationUser, registration.Password);

        if (!creationResult.Succeeded)
        {
            return ThrowErrorView();
        }
        
        var roleResult = await _userManager.AddToRoleAsync(applicationUser, "User");

        if (!roleResult.Succeeded)
        {
            return ThrowErrorView();
        }
        
        var signInResult = await _signInManager.PasswordSignInAsync(registration.Username, registration.Password, 
            true, false);
        
        if (!signInResult.Succeeded)
        {
            ThrowErrorView();
        }
        
        return RedirectToAction("Index", "Store");
    }

    private IActionResult ThrowErrorView()
    {
        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
}