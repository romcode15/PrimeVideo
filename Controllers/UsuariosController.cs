using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p2ExamenWeb.Models;
using p2ExamenWeb.Security;

namespace p2ExamenWeb.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController(UserManager<IdentityUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var rows = new List<UsuarioRolViewModel>();
        foreach (var user in await users.Users.OrderBy(u => u.Email).ToListAsync())
            rows.Add(new(user.Id, user.Email ?? user.UserName ?? user.Id,
                await users.IsInRoleAsync(user, "Administrador") ? "Administrador" : "Consulta"));
        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRol(string id, string rol)
    {
        if (rol is not ("Administrador" or "Consulta")) return BadRequest();
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        // Evitar que un administrador se quite su propio acceso por accidente.
        if (users.GetUserId(User) == id && rol != "Administrador")
        {
            TempData["Mensaje"] = "No puedes quitarte tu propio rol Administrador.";
            return RedirectToAction(nameof(Index));
        }
        var anterior = rol == "Administrador" ? "Consulta" : "Administrador";
        if (!await users.IsInRoleAsync(user, rol))
            IdentitySeed.EnsureSuccess(await users.AddToRoleAsync(user, rol));
        if (await users.IsInRoleAsync(user, anterior))
            IdentitySeed.EnsureSuccess(await users.RemoveFromRoleAsync(user, anterior));
        // Renovar el sello invalida sesiones anteriores tras cambiar permisos.
        IdentitySeed.EnsureSuccess(await users.UpdateSecurityStampAsync(user));
        TempData["Mensaje"] = "Rol actualizado. El usuario debe volver a iniciar sesión.";
        return RedirectToAction(nameof(Index));
    }
}
