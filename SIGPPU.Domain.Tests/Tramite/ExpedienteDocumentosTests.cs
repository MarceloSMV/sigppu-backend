using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class ExpedienteDocumentosTests
{
    private static readonly DateTime Ahora = new(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Expediente CrearEnBorrador() =>
        Expediente.Registrar(
            UsuarioId.Nuevo(), "Empresa de Pruebas SAC", null,
            new PeriodoPractica(DateOnly.FromDateTime(Ahora).AddMonths(-4), null), 3, Ahora);

    private static HuellaArchivo HuellaDePrueba() => HuellaArchivo.CalcularDesde([1, 2, 3]);

    [Fact]
    public void RF08_adjuntar_un_documento_del_mismo_tipo_reemplaza_al_anterior()
    {
        var expediente = CrearEnBorrador();

        expediente.AdjuntarDocumento(TipoDocumento.ConstanciaTrabajo, "clave-1", HuellaDePrueba(), "constancia1.pdf", 100, Ahora);
        expediente.AdjuntarDocumento(TipoDocumento.ConstanciaTrabajo, "clave-2", HuellaDePrueba(), "constancia2.pdf", 200, Ahora);

        Assert.Single(expediente.Documentos);
        Assert.Equal("clave-2", expediente.Documentos[0].ClaveArchivo);
    }

    [Fact]
    public void RN03_tiene_documentos_completos_exige_los_tres_requisitos_y_el_informe()
    {
        var expediente = CrearEnBorrador();
        var requisitos = new[] { TipoDocumento.CartaPresentacion, TipoDocumento.ConstanciaTrabajo, TipoDocumento.ComprobantePago };

        Assert.False(expediente.TieneDocumentosCompletos(requisitos));

        foreach (var tipo in requisitos)
        {
            expediente.AdjuntarDocumento(tipo, $"clave-{tipo}", HuellaDePrueba(), "archivo.pdf", 100, Ahora);
        }

        Assert.False(expediente.TieneDocumentosCompletos(requisitos));

        expediente.AdjuntarVersionInforme("clave-informe", HuellaDePrueba(), 1000, Ahora);

        Assert.True(expediente.TieneDocumentosCompletos(requisitos));
    }

    [Fact]
    public void RF08_retirar_un_documento_inexistente_no_lanza_excepcion()
    {
        var expediente = CrearEnBorrador();

        expediente.RetirarDocumento(DocumentoExpedienteId.Nuevo());

        Assert.Empty(expediente.Documentos);
    }

    [Fact]
    public void RN12_adjuntar_el_informe_fuera_de_borrador_lanza_transicion_no_permitida()
    {
        var expediente = CrearEnBorrador();
        var usuario = UsuarioId.Nuevo();
        expediente.AdjuntarDocumento(TipoDocumento.CartaPresentacion, "c1", HuellaDePrueba(), "a.pdf", 100, Ahora);
        expediente.AdjuntarDocumento(TipoDocumento.ConstanciaTrabajo, "c2", HuellaDePrueba(), "a.pdf", 100, Ahora);
        expediente.AdjuntarDocumento(TipoDocumento.ComprobantePago, "c3", HuellaDePrueba(), "a.pdf", 100, Ahora);
        expediente.AdjuntarVersionInforme("c4", HuellaDePrueba(), 100, Ahora);
        expediente.Enviar(true, usuario, Ahora);

        Assert.Throws<TransicionNoPermitidaExcepcion>(() =>
            expediente.AdjuntarVersionInforme("c5", HuellaDePrueba(), 100, Ahora));
    }
}
