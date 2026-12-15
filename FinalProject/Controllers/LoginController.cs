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
    public IActionResult Login(string username, string password)
    {
        var user = _context.Users.SingleOrDefault(
            u => u.Username == username && u.Password == password);

        if (user != null)
            return RedirectToAction("Index", "Home"); // Success

        ViewBag.Error = "Invalid username or password";
        return View(); // Fail
    }
}