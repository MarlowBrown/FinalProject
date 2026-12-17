using FinalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

[Authorize(Roles = "Admin")]
public class StoreConfigurationController : Controller
{

    private readonly FinalsDatabaseContext _context;

    public StoreConfigurationController(FinalsDatabaseContext context) => _context = context;
    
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

    [HttpPost]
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
    public IActionResult GoToStoreEditView(int id)
    {
        StoreItem? storeItem = _context.StoreItems.Find(id);
        if (storeItem == null)
        {
            return NotFound();
        }

        return View("Store/StoreEditView", storeItem!);
    }

    [HttpPost]
    public IActionResult PerformStoreEdit(StoreItem storeItem)
    {
        if (ModelState.IsValid)
        {
            _context.StoreItems.Update(storeItem);
            _context.SaveChanges();
        }

        return RedirectToAction("StoreIndex");
    }

    [HttpGet]
    public IActionResult GoToStoreDeleteView(int id)
    {
        StoreItem? storeItem = _context.StoreItems.Find(id);
        if (storeItem == null)
        {
            return NotFound();
        }

        return View("Store/StoreDeleteView", storeItem!);
    }

    [HttpPost]
    public IActionResult PerformStoreDelete(int storeItemId)
    {
        StoreItem? storeItem = _context.StoreItems.Find(storeItemId);
        if (storeItem == null)
        {
            return NotFound();
        }
        
        _context.StoreItems.Remove(storeItem);
        _context.SaveChanges();
        return RedirectToAction("StoreIndex");
    }

}