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
        return View("LoginView");
    }

    // POST: Process login
    [HttpPost]
    public IActionResult Login([Bind] UserLogin userLogin)
    {
        IQueryable<User> userLoginQuery = _context.Users.Where(u => u.UserName == userLogin.Username 
                                                                    && u.Password == userLogin.Password);
        
        if (userLoginQuery.Count() == 1) // Don't care if there are users with double accounts for the time being.
            return RedirectToAction("Index", "Home"); // Success

        ViewBag.Error = "Invalid username or password";
        return View("LoginView"); // Fail
    }
}