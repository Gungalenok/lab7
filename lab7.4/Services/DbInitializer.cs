using lab7._4.DAL.Data;
using lab7._4.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace lab7._4.Services;

public static class DbInitializer
{
    public static async Task Seed(ApplicationDbContext context,
        UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
    {
        if (context.Database.IsSqlite())
            await context.Database.EnsureCreatedAsync();
        else
            await context.Database.MigrateAsync();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (!await roles.RoleExistsAsync("admin"))
            Check(await roles.CreateAsync(new IdentityRole("admin")));

        foreach (var email in new[] { "user@mail.ru", "admin@mail.ru" })
        {
            var user = await users.FindByNameAsync(email);
            if (user == null)
            {
                user = new ApplicationUser { UserName = email, Email = email };
                Check(await users.CreateAsync(user, "123456"));
            }

            if (email == "admin@mail.ru" && !await users.IsInRoleAsync(user, "admin"))
                Check(await users.AddToRoleAsync(user, "admin"));
        }
        await transaction.CommitAsync();
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
