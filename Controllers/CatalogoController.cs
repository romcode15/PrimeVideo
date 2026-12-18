using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p2ExamenWeb.Data;
using p2ExamenWeb.Models;

namespace p2ExamenWeb.Controllers;

[Authorize]
public class CatalogoController(PrimeVideoContext context) : Controller
{
    public async Task<IActionResult> Index(string? titulo, string? tipo, int pagina = 1)
    {
        var query = context.Contents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(titulo))
            query = query.Where(c => c.Title.ToLower().Contains(titulo.Trim().ToLower()));
        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(c => c.ContentType == tipo);

        const int tamanioPagina = 20;
        var totalResultados = await query.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalResultados / (double)tamanioPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        return View(new CatalogoViewModel
        {
            Titulo = titulo, Tipo = tipo,
            Pagina = pagina, TamanioPagina = tamanioPagina, TotalResultados = totalResultados,
            Contenidos = await query.OrderBy(c => c.Title).ThenBy(c => c.Id)
                .Skip((pagina - 1) * tamanioPagina).Take(tamanioPagina).ToListAsync()
        });
    }

    public async Task<IActionResult> Details(int id, string? titulo, string? tipo, int pagina = 1)
    {
        ViewData["TituloFiltro"] = titulo;
        ViewData["TipoFiltro"] = tipo;
        ViewData["Pagina"] = pagina;
        var content = await context.Contents.AsNoTracking()
            .Include(c => c.Genres).Include(c => c.Countries)
            .SingleOrDefaultAsync(c => c.Id == id);
        return content is null ? NotFound() : View(content);
    }
}
