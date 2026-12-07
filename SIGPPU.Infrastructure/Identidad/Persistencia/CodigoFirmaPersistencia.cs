using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

// Codigos para firmar el informe de aprobacion (cambio #45). Solo se guarda el hash del codigo.
public class CodigoFirmaConfiguracion : IEntityTypeConfiguration<CodigoFirma>
{
    public void Configure(EntityTypeBuilder<CodigoFirma> builder)
    {
        builder.ToTable("codigos_firma", "identidad");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasConversion(id => id.Valor, valor => new CodigoFirmaId(valor)).ValueGeneratedNever();
        builder.Property(c => c.Referencia).HasColumnName("referencia");
        builder.Property(c => c.UsuarioId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("usuario_id");
        builder.Property(c => c.CodigoHash).HasColumnName("codigo_hash").HasMaxLength(200);
        builder.Property(c => c.Expira).HasColumnName("expira");
        builder.Property(c => c.IntentosFallidos).HasColumnName("intentos_fallidos");
        builder.Property(c => c.FechaUso).HasColumnName("fecha_uso");
        builder.Property(c => c.Anulado).HasColumnName("anulado");
        builder.HasIndex(c => new { c.Referencia, c.UsuarioId });
        builder.Ignore(c => c.EventosDominio);
    }
}

public class CodigoFirmaRepositorio(SigppuDbContext contexto) : ICodigoFirmaRepositorio
{
    public async Task<IReadOnlyList<CodigoFirma>> ListarPendientesAsync(
        Guid referencia, UsuarioId usuarioId, CancellationToken cancelacion = default) =>
        await contexto.CodigosFirma
            .Where(c => c.Referencia == referencia && c.UsuarioId == usuarioId && !c.Anulado && c.FechaUso == null)
            .OrderByDescending(c => c.Expira)
            .ToListAsync(cancelacion);

    public void Agregar(CodigoFirma codigo) => contexto.CodigosFirma.Add(codigo);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
