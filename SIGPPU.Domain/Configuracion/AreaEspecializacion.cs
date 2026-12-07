using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public readonly record struct AreaEspecializacionId(Guid Valor)
{
    public static AreaEspecializacionId Nuevo() => new(Guid.NewGuid());
}

// Catalogo de areas de especializacion (lista interna estandarizada). La IA clasifica cada informe en una de estas
// areas y cada docente declara las suyas; al cruzar codigos con codigos la coincidencia es exacta. Lo administra el
// presidente de la comision: puede agregar, editar y desactivar areas, nunca borrarlas, porque docentes e informes ya
// clasificados las referencian por codigo. OTRO siempre existe y no se desactiva (cambio #38).
public class AreaEspecializacion : RaizAgregado<AreaEspecializacionId>
{
    public const string CodigoOtro = "OTRO";
    public const int LargoMaximoCodigo = 30;
    public const int LargoMaximoNombre = 80;

    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public int Orden { get; private set; }
    public bool Activa { get; private set; }

    private AreaEspecializacion()
    {
    }

    public static AreaEspecializacion Registrar(string codigo, string nombre, string descripcion, int orden)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ExcepcionDominio("El código del área es obligatorio.");
        }

        ExigirNombre(nombre);

        return new AreaEspecializacion
        {
            Id = AreaEspecializacionId.Nuevo(),
            Codigo = NormalizarCodigo(codigo),
            Nombre = nombre.Trim(),
            Descripcion = descripcion.Trim(),
            Orden = orden,
            Activa = true,
        };
    }

    public static string NormalizarCodigo(string codigo) => codigo.Trim().ToUpperInvariant();

    // Codigo estable a partir del nombre: "Inteligencia artificial" -> INTELIGENCIA_ARTIFICIAL.
    public static string CodigoDesdeNombre(string nombre)
    {
        var sinTildes = new string(nombre.Trim().Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
            .ToArray());
        var partes = System.Text.RegularExpressions.Regex.Split(sinTildes.ToUpperInvariant(), "[^A-Z0-9]+")
            .Where(p => p.Length > 0);
        var codigo = string.Join('_', partes);
        if (codigo.Length == 0)
        {
            throw new ExcepcionDominio("El nombre del área debe tener letras o números.");
        }

        return codigo.Length <= LargoMaximoCodigo ? codigo : codigo[..LargoMaximoCodigo].TrimEnd('_');
    }

    public bool EsOtro => Codigo == CodigoOtro;

    public void Editar(string nombre, string descripcion)
    {
        ExigirNombre(nombre);
        Nombre = nombre.Trim();
        Descripcion = (descripcion ?? string.Empty).Trim();
    }

    public void Desactivar()
    {
        if (EsOtro)
        {
            throw new ExcepcionDominio("El área \"Otro\" no se puede desactivar: es la que usa la IA cuando ninguna otra corresponde.");
        }

        Activa = false;
    }

    public void Reactivar() => Activa = true;

    private static void ExigirNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ExcepcionDominio("El nombre del área es obligatorio.");
        }

        if (nombre.Trim().Length > LargoMaximoNombre)
        {
            throw new ExcepcionDominio($"El nombre del área admite como máximo {LargoMaximoNombre} caracteres.");
        }
    }
}
