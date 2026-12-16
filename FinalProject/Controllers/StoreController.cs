using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class StoreController : Controller
{

    private readonly FinalsDatabaseContext _context;

    public StoreController(FinalsDatabaseContext context) => _context = context;
    
    [HttpGet]
    public IActionResult Index()
    {
        return View("Store/ItemListView",_context.StoreItems.ToList());
    }

    [HttpPost]
    public IActionResult Logout()
    {
        StoredCookies storedCookies = new StoredCookies(HttpContext.Response.Cookies);
        storedCookies.RemoveLoginFromCookies();

        return RedirectToAction("Index", "Login");
    }
    
    //[HttpPost]
    //public IActionResult 
}