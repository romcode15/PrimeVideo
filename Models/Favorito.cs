namespace p2ExamenWeb.Models;

public sealed class Favorito
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    // Solo el identificador: el contenido pertenece al contexto Database First.
    public int ContenidoId { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
