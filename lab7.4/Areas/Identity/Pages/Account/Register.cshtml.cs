using System.ComponentModel.DataAnnotations;
using lab7._4.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab7._4.Areas.Identity.Pages.Account;

public class RegisterModel(UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Введите почту.")]
    [EmailAddress(ErrorMessage = "Проверьте адрес почты.")]
    public string Email { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Введите пароль."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [BindProperty, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Пароли должны совпадать.")]
    public string ConfirmPassword { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = new ApplicationUser { Email = Email, UserName = Email };
        var result = await users.CreateAsync(user, Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return Page();
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");
    }
}
