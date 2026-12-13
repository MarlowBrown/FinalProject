using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class LoginController : Controller
{
    private readonly FinalsDatabaseContext _context;

    // GET: Login form
    public IActionResult Login()
    {
        return View();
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

internal class ApplicationDbContext
{
}