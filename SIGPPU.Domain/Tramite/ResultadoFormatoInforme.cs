namespace SIGPPU.Domain.Tramite;

// Objeto de valor: lo que el Tramite necesita saber de la prerrevision del informe vigente para decidir el envio
// (D-29, modifica RN-05). Lo produce el contexto Prerrevision; aqui solo viaja el resultado, nunca sus entidades.
public sealed record ResultadoFormatoInforme(bool FormatoAprobado, int PuntosPendientes)
{
    public static ResultadoFormatoInforme Aprobado { get; } = new(true, 0);
}
