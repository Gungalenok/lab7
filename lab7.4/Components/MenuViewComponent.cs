using lab7._4.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab7._4.Components;

public class MenuViewComponent : ViewComponent
{
    private readonly List<MenuItem> _menuItems = new()
    {
        new() { Controller = "Home", Action = "Index", Text = "Лб 4" },
        new() { Controller = "Product", Action = "Index", Text = "Каталог" },
        new() { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
    };

    public IViewComponentResult Invoke()
    {
        var route = ViewContext.RouteData.Values;
        var controller = route["controller"]?.ToString();
        var area = route["area"]?.ToString() ?? "";

        foreach (var item in _menuItems)
        {
            bool isCurrent = item.IsPage
                ? item.Area.Equals(area, StringComparison.OrdinalIgnoreCase)
                : item.Controller.Equals(controller, StringComparison.OrdinalIgnoreCase);
            item.Active = isCurrent ? "active" : "";
        }

        return View(_menuItems);
    }
}
