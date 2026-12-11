using FindYours.Web.Modelos;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FindYours.Web.Datos;

public class FindYoursDbContext : IdentityDbContext<UsuarioAplicacion>
{
    public FindYoursDbContext(DbContextOptions<FindYoursDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<CasoPersonaDesaparecida> CasosPersonasDesaparecidas => Set<CasoPersonaDesaparecida>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CasoPersonaDesaparecida>()
            .HasOne(c => c.UsuarioResponsable)
            .WithMany()
            .HasForeignKey(c => c.UsuarioResponsableId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}