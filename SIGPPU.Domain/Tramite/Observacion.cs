using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Domain.Tramite;

public sealed record Observacion
{
    public PuntoEstructuraId PuntoEstructuraId { get; }
    public ItemObservacionId ItemObservacionId { get; }
    public string Justificacion { get; }

    public Observacion(PuntoEstructuraId puntoEstructuraId, ItemObservacionId itemObservacionId, string justificacion)
    {
        if (string.IsNullOrWhiteSpace(justificacion))
        {
            throw new ExcepcionDominio("La observacion requiere una justificacion (RN-09).");
        }

        PuntoEstructuraId = puntoEstructuraId;
        ItemObservacionId = itemObservacionId;
        Justificacion = justificacion;
    }
}
