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
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        StoredCookies storedCookies = new StoredCookies(HttpContext.Response.Cookies);
        storedCookies.RemoveLoginFromCookies();

        return RedirectToAction("Index", "Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddItemToCart([Bind("StoreItemId,Name,Description,Price")] StoreItem storeItem)
    {
        // Load session, get the current items, and then add a new item
        StoreSession storeSession = new StoreSession(HttpContext.Session);

        List<StoreItem> storeItems = storeSession.GetStoreItems();
        storeItems.Add(storeItem);
        
        storeSession.SetStoreItems(storeItems);

        // Refresh the page (maybe change in the future??
        return RedirectToAction("Index");
    }
}