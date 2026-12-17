using FinalProject.Models.CartLogic;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class CartController : Controller
{

    private StoreSession _storeSession;

    public CartController()
    {
        _storeSession = new StoreSession(HttpContext.Session);
    }

    [HttpGet]
    public IActionResult GoToCartView()
    {
        return View("CartView", new Cart(_storeSession.GetStoreItems()));
    }



}