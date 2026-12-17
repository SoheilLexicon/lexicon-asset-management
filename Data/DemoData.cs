using AssetManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Data;

public static class DemoData
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (context.Database.GetDbConnection().Database != "Lexicon_AssetManagement_Final")
            throw new InvalidOperationException("Demo setup only supports the isolated final-project database.");

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));
        }

        await AddDemoUser("admin@assetdemo.invalid", "Admin", "ASSET_DEMO_ADMIN_PASSWORD");
        await AddDemoUser("viewer@assetdemo.invalid", "User", "ASSET_DEMO_USER_PASSWORD");

        if (!await context.Assets.AnyAsync())
        {
            context.Assets.AddRange(
                new Asset { Brand = "Lenovo", Model = "ThinkPad T14", Office = "Lund", CategoryId = 1, PurchaseDate = new DateTime(2026, 9, 15), PriceSEK = 12500, Status = "Assigned" },
                new Asset { Brand = "Dell", Model = "OptiPlex 7010", Office = "Malmö", CategoryId = 2, PurchaseDate = new DateTime(2026, 8, 1), PriceSEK = 7400, Status = "Available" },
                new Asset { Brand = "Samsung", Model = "Galaxy A55", Office = "Lund", CategoryId = 3, PurchaseDate = new DateTime(2026, 10, 5), PriceSEK = 4200, Status = "Repair" });
            await context.SaveChangesAsync();
        }

        async Task AddDemoUser(string email, string role, string variable)
        {
            var user = await users.FindByEmailAsync(email);
            if (user != null)
            {
                if (!await users.IsInRoleAsync(user, role))
                    throw new InvalidOperationException("Existing account does not have the expected demo role.");
                return;
            }

            var password = Environment.GetEnvironmentVariable(variable)
                ?? throw new InvalidOperationException("Set demo password environment variables before seeding.");
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            Check(await users.CreateAsync(user, password));
            Check(await users.AddToRoleAsync(user, role));
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
