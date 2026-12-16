using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class LoginController : Controller
{
    private readonly FinalsDatabaseContext _context;

    public LoginController(FinalsDatabaseContext context) => _context = context;
    
    // GET: Login form
    [HttpGet]
    public IActionResult Index()
    {
        // Check if our login cookie is not expired
        // if expired, show login screen,
        // if not, write to session and proceed to the store view.
        StoredCookies storedCookies = new StoredCookies(HttpContext.Request.Cookies);
        User? user = storedCookies.GetLoginCookie();
        if (user != null)
        {
            // write to session and show store index view
            return RedirectToAction("Index", "Store"); // Success
        }
        // prompt for login
        return View("LoginView");
    }

    // POST: Process login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login([Bind("Username,Password")] UserLogin userLogin)
    {
        /*
        // Validation for user login
        if (!ModelState.IsValid)
        {
            return View("LoginView");
        }
        
        IQueryable<User> userLoginQuery = _context.Users.Where(u => u.UserName == userLogin.Username 
                                                                    && u.Password == userLogin.Password);
        
        // Don't care if there are users with double accounts for the time being.
        if (userLoginQuery.Count() == 1)
        {
            User validUser = userLoginQuery.First();
            
            // Write back login cookie to browser and store in session
            StoredCookies storedCookies = new StoredCookies(HttpContext.Response.Cookies);
            storedCookies.SetLoginCookie(validUser);
            
            return RedirectToAction("Index", "Store"); // Success
        }
        */

        ViewBag.Error = "Invalid username or password";
        return View("LoginView"); // Fail
    }
}