using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Servicios;

public static class RegistroExpedienteServicio
{
    public static Expediente Registrar(UsuarioId estudianteId, bool estudianteYaTieneExpediente, DateTime ahoraUtc)
    {
        if (estudianteYaTieneExpediente)
        {
            throw new ExcepcionDominio("Ya tienes un expediente de prácticas; cada estudiante tiene uno solo (RN-04).");
        }

        return Expediente.Registrar(estudianteId, ahoraUtc);
    }
}
