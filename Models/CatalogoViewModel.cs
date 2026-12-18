using p2ExamenWeb.Models.PrimeVideo;

namespace p2ExamenWeb.Models;

public sealed class CatalogoViewModel
{
    public string? Titulo { get; init; }
    public string? Tipo { get; init; }
    public int Pagina { get; init; } = 1;
    public int TamanioPagina { get; init; } = 20;
    public int TotalResultados { get; init; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalResultados / (double)TamanioPagina));
    public int PrimerResultado => TotalResultados == 0 ? 0 : (Pagina - 1) * TamanioPagina + 1;
    public int UltimoResultado => (Pagina - 1) * TamanioPagina + Contenidos.Count;
    public IReadOnlyList<Content> Contenidos { get; init; } = [];
}

public sealed record DistribucionItem(string Tipo, int Cantidad);
public sealed record AnioItem(short Anio, int Cantidad);
public sealed record ReportesViewModel(IReadOnlyList<DistribucionItem> Distribucion, IReadOnlyList<AnioItem> Anios);
public sealed record UsuarioRolViewModel(string Id, string Email, string Rol);
