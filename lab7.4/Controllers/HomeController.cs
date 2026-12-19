using lab7._4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace lab7._4.Controllers;

public class HomeController : Controller
{
    private readonly List<ListDemo> _listDemo;

    public HomeController()
    {
        _listDemo = new List<ListDemo>
        {
            new() { ListItemValue = 1, ListItemText = "Item 1" },
            new() { ListItemValue = 2, ListItemText = "Item 2" },
            new() { ListItemValue = 3, ListItemText = "Item 3" }
        };
    }

    [HttpGet]
    public IActionResult Index(int? item)
    {
        ViewData["Text"] = "Лабораторная работа №4";
        ViewData["Lst"] = new SelectList(_listDemo, nameof(ListDemo.ListItemValue),
            nameof(ListDemo.ListItemText), item);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Index")]
    public IActionResult Submit(int item)
    {
        return RedirectToAction(nameof(Index), new { item });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
