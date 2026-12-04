using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public sealed class ReglaPrerrevision : EntidadBase<ReglaPrerrevisionId>
{
    public string Codigo { get; private set; } = string.Empty;
    public string Tipo { get; private set; } = string.Empty;
    public string ParametrosJson { get; private set; } = "{}";
    public bool Activa { get; private set; }

    private ReglaPrerrevision()
    {
    }

    public static ReglaPrerrevision Crear(string codigo, string tipo, string parametrosJson, bool activa)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ExcepcionDominio("El codigo de la regla es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(tipo))
        {
            throw new ExcepcionDominio("El tipo de la regla es obligatorio.");
        }

        return new ReglaPrerrevision
        {
            Id = ReglaPrerrevisionId.Nuevo(),
            Codigo = codigo,
            Tipo = tipo,
            ParametrosJson = string.IsNullOrWhiteSpace(parametrosJson) ? "{}" : parametrosJson,
            Activa = activa,
        };
    }

    public void Desactivar() => Activa = false;

    public void Activar() => Activa = true;
}
