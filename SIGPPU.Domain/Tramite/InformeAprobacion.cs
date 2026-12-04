using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct InformeAprobacionId(Guid Valor)
{
    public static InformeAprobacionId Nuevo() => new(Guid.NewGuid());
}

public sealed class InformeAprobacion : EntidadBase<InformeAprobacionId>
{
    public UsuarioId PresidenteId { get; private set; }
    public DateTime FechaFirmaPresidente { get; private set; }
    public UsuarioId? DocenteCofirmanteId { get; private set; }
    public DateTime? FechaFirmaDocente { get; private set; }

    private InformeAprobacion()
    {
    }

    public bool EstaCompleto => DocenteCofirmanteId is not null;

    public static InformeAprobacion Emitir(UsuarioId presidenteId, DateTime fecha) => new()
    {
        Id = InformeAprobacionId.Nuevo(),
        PresidenteId = presidenteId,
        FechaFirmaPresidente = fecha,
    };

    public void FirmarDocente(UsuarioId docenteId, DateTime fecha)
    {
        if (DocenteCofirmanteId is not null)
        {
            throw new ExcepcionDominio("El informe de aprobacion ya tiene la firma del docente.");
        }

        DocenteCofirmanteId = docenteId;
        FechaFirmaDocente = fecha;
    }
}
