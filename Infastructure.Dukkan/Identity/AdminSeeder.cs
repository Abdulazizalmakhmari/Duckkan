using System;
using System.Collections.Generic;
using System.Text;
using Infastructure.Dukkan.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Infastructure.Dukkan.Identity;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string? email,
        string? password)
    {
        using var scope = services.CreateScope();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<AppUser>>();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(
                    new IdentityRole(role));

                EnsureSuccess(result);
            }
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
            return;

        var admin = await users.FindByEmailAsync(email);

        if (admin is not null)
        {
            if (!await users.IsInRoleAsync(admin, "Admin"))
            {
                throw new InvalidOperationException(
                    "Admin email is already registered.");
            }

            return;
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        admin = new AppUser
        {
            UserName = email,
            Email = email
        };

        EnsureSuccess(
            await users.CreateAsync(admin, password));

        EnsureSuccess(
            await users.AddToRoleAsync(admin, "Admin"));

        await transaction.CommitAsync();
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}