using Microsoft.AspNetCore.Identity;

namespace p2ExamenWeb.Security;

public static class IdentitySeed
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "Administrador", "Consulta" })
        {
            if (!await roles.RoleExistsAsync(role))
                EnsureSuccess(await roles.CreateAsync(new IdentityRole(role)));
        }

        // El administrador se indica expresamente en Secret Manager.
        // Nunca se promueve automáticamente al primer usuario registrado.
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email)) return;

        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Configura BootstrapAdmin:Password en Secret Manager.");
            admin = new IdentityUser { UserName = email, Email = email };
            EnsureSuccess(await users.CreateAsync(admin, password));
        }
        if (!await users.IsInRoleAsync(admin, "Administrador"))
            EnsureSuccess(await users.AddToRoleAsync(admin, "Administrador"));
    }

    public static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
