using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class AreaEspecializacionConfiguracion : IEntityTypeConfiguration<AreaEspecializacion>
{
    public void Configure(EntityTypeBuilder<AreaEspecializacion> builder)
    {
        builder.ToTable("areas_especializacion", "configuracion");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasConversion(id => id.Valor, valor => new AreaEspecializacionId(valor))
            .ValueGeneratedNever();
        builder.Property(a => a.Codigo).HasColumnName("codigo").HasMaxLength(30).IsRequired();
        builder.HasIndex(a => a.Codigo).IsUnique();
        builder.Property(a => a.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Descripcion).HasColumnName("descripcion").HasMaxLength(500).IsRequired();
        builder.Property(a => a.Orden).HasColumnName("orden");
        builder.Property(a => a.Activa).HasColumnName("activa");
    }
}

public class PerfilDocenteConfiguracion : IEntityTypeConfiguration<PerfilDocente>
{
    public void Configure(EntityTypeBuilder<PerfilDocente> builder)
    {
        builder.ToTable("perfiles_docente", "configuracion");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Valor, valor => new PerfilDocenteId(valor))
            .ValueGeneratedNever();
        builder.Property(p => p.DocenteId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("docente_id");
        builder.HasIndex(p => p.DocenteId).IsUnique();
        builder.Property<List<string>>("_areas").HasColumnName("areas").HasColumnType("text[]");
        builder.Ignore(p => p.Areas);
    }
}

public class AreaEspecializacionRepositorio(SigppuDbContext contexto) : IAreaEspecializacionRepositorio
{
    public async Task<IReadOnlyList<AreaEspecializacion>> ListarActivasAsync(CancellationToken cancelacion = default) =>
        await contexto.AreasEspecializacion.Where(a => a.Activa).OrderBy(a => a.Orden).ToListAsync(cancelacion);

    public async Task<IReadOnlyList<AreaEspecializacion>> ListarTodasAsync(CancellationToken cancelacion = default) =>
        await contexto.AreasEspecializacion.OrderBy(a => a.Orden).ToListAsync(cancelacion);

    public Task<AreaEspecializacion?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default) =>
        contexto.AreasEspecializacion.FirstOrDefaultAsync(a => a.Codigo == codigo, cancelacion);

    public void Agregar(AreaEspecializacion area) => contexto.AreasEspecializacion.Add(area);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}

public class PerfilDocenteRepositorio(SigppuDbContext contexto) : IPerfilDocenteRepositorio
{
    public async Task<IReadOnlyList<PerfilDocente>> ListarAsync(CancellationToken cancelacion = default) =>
        await contexto.PerfilesDocente.ToListAsync(cancelacion);

    public Task<PerfilDocente?> BuscarPorDocenteAsync(UsuarioId docenteId, CancellationToken cancelacion = default) =>
        contexto.PerfilesDocente.FirstOrDefaultAsync(p => p.DocenteId == docenteId, cancelacion);

    public async Task AgregarAsync(PerfilDocente perfil, CancellationToken cancelacion = default) =>
        await contexto.PerfilesDocente.AddAsync(perfil, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
