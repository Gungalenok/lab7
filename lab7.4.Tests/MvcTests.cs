using lab7._4.Controllers;
using lab7._4.Components;
using lab7._4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Routing;

namespace Lab74.Tests;

public class MvcTests
{
    [Fact]
    public void Index_ПередаётЗаголовокИВариантыСписка()
    {
        var controller = new HomeController();
        var view = Assert.IsType<ViewResult>(controller.Index(null));
        Assert.Equal("Лабораторная работа №4", view.ViewData["Text"]);
        var items = Assert.IsType<SelectList>(view.ViewData["Lst"]);
        Assert.Equal(new[] { "1", "2", "3" }, items.Select(i => i.Value));
        Assert.Equal(new[] { "Item 1", "Item 2", "Item 3" }, items.Select(i => i.Text));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Submit_СохраняетВыборПриПеренаправлении(int item)
    {
        var result = new HomeController().Submit(item);
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        var value = Assert.IsType<int>(redirect.RouteValues!["item"]);
        var page = Assert.IsType<ViewResult>(new HomeController().Index(value));
        var list = Assert.IsType<SelectList>(page.ViewData["Lst"]);
        Assert.Equal(item.ToString(), Assert.Single(list, i => i.Selected).Value);
    }

    [Theory]
    [InlineData("Home", "", "Лб 4")]
    [InlineData("Product", "", "Каталог")]
    [InlineData("product", "", "Каталог")]
    [InlineData(null, "Admin", "Администрирование")]
    [InlineData(null, "Identity", null)]
    public void Меню_ПодсвечиваетПунктПоМаршруту(string? controller, string area, string? expected)
    {
        var menu = new MenuViewComponent();
        var route = new RouteData();
        route.Values["controller"] = controller;
        route.Values["area"] = area;
        menu.ViewComponentContext.ViewContext.RouteData = route;

        var result = Assert.IsType<ViewViewComponentResult>(menu.Invoke());
        var items = Assert.IsAssignableFrom<IEnumerable<MenuItem>>(result.ViewData!.Model);
        Assert.Equal(3, items.Count());
        Assert.All(items, item => Assert.Equal(item.Text == expected ? "active" : "", item.Active));
        if (expected != null)
            Assert.Single(items, item => item.Text == expected);
    }
}
