using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class StoreController : Controller
{

    private readonly FinalsDatabaseContext _context;

    public StoreController(FinalsDatabaseContext context) => _context = context;
    
    [HttpGet]
    public IActionResult StoreIndex()
    {
        return View("Store/StoreIndexView", _context.StoreItems.ToList());
    }

    [HttpGet]
    public IActionResult GoToStoreAddView()
    {
        return View("Store/StoreAddView");
    }

    public IActionResult PerformStoreAdd([Bind("Name,Description,Price")] StoreItem storeItem)
    {
        if (ModelState.IsValid)
        {
            _context.StoreItems.Add(storeItem);
            _context.SaveChanges();
            return RedirectToAction("StoreIndex");
        }
        else
        {
            ModelState.AddModelError("", "There are errors in the form");
            return View("Store/StoreAddView", storeItem);
        }
    }

    [HttpGet]
    public IActionResult GoToStoreEditView()
    {
        throw new NotImplementedException();
    }

    public IActionResult PerformStoreEdit()
    {
        throw new NotImplementedException();
    }

    [HttpDelete]
    public IActionResult GoToStoreDeleteView()
    {
        throw new NotImplementedException();
    }

    public IActionResult PerformStoreDelete()
    {
        throw new NotImplementedException();
    }
    
}