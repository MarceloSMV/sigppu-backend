using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct InformeAprobacionId(Guid Valor)
{
    public static InformeAprobacionId Nuevo() => new(Guid.NewGuid());
}

// RN-14 (cambio #45): doble firma del informe de aprobacion. Firma el docente evaluador, que lo emite (carga su informe
// con su codigo), y el presidente, que lo aprueba en nombre de la comision (con su codigo). El archivo es el que
// adjunto el docente en su evaluacion conforme.
public sealed class InformeAprobacion : EntidadBase<InformeAprobacionId>
{
    public UsuarioId DocenteEvaluadorId { get; private set; }
    public DateTime FechaFirmaDocente { get; private set; }
    public UsuarioId PresidenteId { get; private set; }
    public DateTime FechaFirmaPresidente { get; private set; }

    private InformeAprobacion()
    {
    }

    public static InformeAprobacion Firmar(
        UsuarioId docenteEvaluadorId, DateTime fechaFirmaDocente, UsuarioId presidenteId, DateTime fechaFirmaPresidente) => new()
    {
        Id = InformeAprobacionId.Nuevo(),
        DocenteEvaluadorId = docenteEvaluadorId,
        FechaFirmaDocente = fechaFirmaDocente,
        PresidenteId = presidenteId,
        FechaFirmaPresidente = fechaFirmaPresidente,
    };
}
