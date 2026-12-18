using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using p2ExamenWeb.Models;

namespace p2ExamenWeb.Data;

public sealed class ApplicationIdentityContext(DbContextOptions<ApplicationIdentityContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Favorito>(entity =>
        {
            entity.HasIndex(f => new { f.UsuarioId, f.ContenidoId }).IsUnique();
            entity.HasOne<IdentityUser>().WithMany().HasForeignKey(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
