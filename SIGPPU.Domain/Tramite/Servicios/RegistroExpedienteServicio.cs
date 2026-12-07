using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Servicios;

// Servicio de dominio: abrir un expediente depende de los demas expedientes del estudiante (RN-04), algo que un
// solo agregado no puede verificar. Es la unica puerta de entrada a Expediente.Registrar.
// RN-04 modificada (cambio #32): un estudiante tiene un UNICO expediente, en tramite o concluido. Las practicas se
// acreditan una sola vez; las correcciones (devolucion por incompleto, observaciones) se hacen en el mismo expediente.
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
