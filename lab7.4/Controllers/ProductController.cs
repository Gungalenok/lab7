using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lab7._4.Controllers;

public class ProductController : Controller
{
    public IActionResult Index() => View();

    [Authorize]
    public IActionResult UserProducts() => View();
}
