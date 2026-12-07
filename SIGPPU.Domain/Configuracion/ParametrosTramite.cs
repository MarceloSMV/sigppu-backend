using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public class ParametrosTramite : RaizAgregado<ParametrosTramiteId>
{
    private readonly List<TipoDocumento> _requisitosObligatorios = [];

    public int DuracionMinimaMeses { get; private set; }
    public int HorasMinimas { get; private set; }
    public int PlazoSubsanacionDiasHabiles { get; private set; }
    public int TamanoMaximoMb { get; private set; }
    public int CicloMinimo { get; private set; }
    public int CreditosMinimos { get; private set; }
    public IReadOnlyList<TipoDocumento> RequisitosObligatorios => _requisitosObligatorios;

    private ParametrosTramite()
    {
    }

    public static ParametrosTramite Registrar(
        int duracionMinimaMeses,
        int plazoSubsanacionDiasHabiles,
        int tamanoMaximoMb,
        IEnumerable<TipoDocumento> requisitosObligatorios,
        int cicloMinimo = 6,
        int creditosMinimos = 141,
        int horasMinimas = 300)
    {
        if (horasMinimas <= 0)
        {
            throw new ExcepcionDominio("Las horas minimas de practica deben ser mayores que cero (RN-02).");
        }

        if (duracionMinimaMeses <= 0 || plazoSubsanacionDiasHabiles <= 0 || tamanoMaximoMb <= 0)
        {
            throw new ExcepcionDominio("Los parametros del tramite deben ser mayores que cero.");
        }

        if (cicloMinimo <= 0 || creditosMinimos <= 0)
        {
            throw new ExcepcionDominio("El ciclo minimo y los creditos minimos deben ser mayores que cero (RN-17).");
        }

        var parametros = new ParametrosTramite
        {
            Id = ParametrosTramiteId.Nuevo(),
            DuracionMinimaMeses = duracionMinimaMeses,
            HorasMinimas = horasMinimas,
            PlazoSubsanacionDiasHabiles = plazoSubsanacionDiasHabiles,
            TamanoMaximoMb = tamanoMaximoMb,
            CicloMinimo = cicloMinimo,
            CreditosMinimos = creditosMinimos,
        };

        parametros._requisitosObligatorios.AddRange(requisitosObligatorios.Distinct());
        return parametros;
    }
}
