using FinalProject.Models.CartLogic;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class CartController : Controller
{
    
    [HttpGet]
    public IActionResult GoToCartView()
    {
        StoreSession storeSession = new StoreSession(HttpContext.Session);
        return View("CartView", new Cart(storeSession.GetStoreItems()));
    }
    
}