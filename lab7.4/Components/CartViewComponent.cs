using Microsoft.AspNetCore.Mvc;

namespace lab7._4.Components;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
