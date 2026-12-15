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
            throw new NullReferenceException("Id of store item not found in database");
        }

        return View("Store/StoreEditView", storeItem!);
    }  

    [HttpPut]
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
            throw new NullReferenceException("Id of store item not found in database");
        }

        return View("Store/StoreDeleteView", storeItem!);
    }

    [HttpPost]
    public IActionResult PerformStoreDelete(int storeItemId)
    {
        StoreItem? storeItem = _context.StoreItems.Find(storeItemId);
        if (storeItem == null)
        {
            throw new NullReferenceException("Id of store item not found in database");
        }
        
        _context.StoreItems.Remove(storeItem);
        _context.SaveChanges();
        return RedirectToAction("StoreIndex");
    }



    [HttpGet]
    public IActionResult ItemListView()
    {
        return View("Store/ItemListView",_context.StoreItems.ToList());
    }
}