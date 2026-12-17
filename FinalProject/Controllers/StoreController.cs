using FinalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

[Route("store")]
[Route("store/items")]
[Authorize]
public class StoreController : Controller
{

    private readonly FinalsDatabaseContext _context;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public StoreController(FinalsDatabaseContext context, SignInManager<ApplicationUser> signInManager)
    {
        _context = context;
        _signInManager = signInManager;
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        return View("Store/ItemListView",_context.StoreItems.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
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