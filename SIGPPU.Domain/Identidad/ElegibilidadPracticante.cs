using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

// Datos academicos del padron de la universidad que importan para habilitar el tramite.
public sealed record DatosAcademicos(bool Matriculado, int Ciclo, int CreditosAprobados, string? Correo);

// RN-17 (cambio #53): requisitos minimos configurables por la Secretaria (parametros del tramite).
public sealed record RequisitosElegibilidad(int CicloMinimo, int CreditosMinimos);

// Specification: decide si un estudiante del padron puede ser habilitado y, si no, por que. Vive en el dominio para que
// la misma regla se use al buscar (para mostrar el motivo) y al habilitar (Practicante.Habilitar la exige).
public static class ElegibilidadPracticante
{
    // Ciclo superior al minimo y creditos aprobados suficientes.
    public static bool CumpleRequisitos(DatosAcademicos datos, RequisitosElegibilidad requisitos) =>
        datos.Ciclo > requisitos.CicloMinimo && datos.CreditosAprobados >= requisitos.CreditosMinimos;

    public static string? MotivoNoElegible(DatosAcademicos datos, RequisitosElegibilidad requisitos)
    {
        if (!datos.Matriculado)
        {
            return "no está matriculado en el periodo actual.";
        }

        if (!CumpleRequisitos(datos, requisitos))
        {
            return $"no cumple los requisitos mínimos (RN-17): ciclo superior a {requisitos.CicloMinimo} y al menos " +
                   $"{requisitos.CreditosMinimos} créditos aprobados.";
        }

        return string.IsNullOrWhiteSpace(datos.Correo) ? "la universidad no tiene registrado su correo." : null;
    }

    public static void ExigirElegible(DatosAcademicos datos, RequisitosElegibilidad requisitos)
    {
        if (MotivoNoElegible(datos, requisitos) is { } motivo)
        {
            throw new ExcepcionDominio($"El estudiante {motivo}");
        }
    }
}
