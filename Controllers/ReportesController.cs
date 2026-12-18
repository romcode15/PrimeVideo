using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p2ExamenWeb.Data;
using p2ExamenWeb.Models;

namespace p2ExamenWeb.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController(PrimeVideoContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var catalogo = context.Contents.AsNoTracking()
            .Where(c => c.ContentType == "MOVIE" || c.ContentType == "TV_SHOW");
        var distribucion = await catalogo.GroupBy(c => c.ContentType)
            .OrderBy(g => g.Key)
            .Select(g => new DistribucionItem(g.Key, g.Count())).ToListAsync();
        var anios = await catalogo.Where(c => c.ReleaseYear.HasValue)
            .GroupBy(c => c.ReleaseYear!.Value)
            .OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key)
            .Take(5).Select(g => new AnioItem(g.Key, g.Count())).ToListAsync();
        return View(new ReportesViewModel(distribucion, anios));
    }
}
