using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class ExpedienteTests
{
    private static readonly DateTime Ahora = new(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Expediente CrearEnBorrador(int mesesDesdeInicio = 4) =>
        Expediente.Registrar(
            UsuarioId.Nuevo(),
            "Empresa de Pruebas SAC",
            "20123456789",
            new PeriodoPractica(DateOnly.FromDateTime(Ahora).AddMonths(-mesesDesdeInicio), null),
            3,
            Ahora);

    private static ResultadoPunto[] ResultadosConformes() =>
        [ResultadoPunto.Crear(PuntoEstructuraId.Nuevo(), ResultadoPuntoValor.Correcto, null, null)];

    private static ResultadoPunto[] ResultadosObservados() =>
        [ResultadoPunto.Crear(PuntoEstructuraId.Nuevo(), ResultadoPuntoValor.Observado, ItemObservacionId.Nuevo(), "Falta evidencia")];

    private static (Expediente Expediente, UsuarioId Docente, UsuarioId Presidente) LlevarA(EstadoExpediente destino, bool conforme = true)
    {
        var expediente = CrearEnBorrador();
        var secretaria = UsuarioId.Nuevo();
        var docente = UsuarioId.Nuevo();
        var presidente = UsuarioId.Nuevo();

        if (destino == EstadoExpediente.Borrador)
        {
            return (expediente, docente, presidente);
        }

        expediente.Enviar(true, secretaria, Ahora);
        if (destino == EstadoExpediente.Presentado)
        {
            return (expediente, docente, presidente);
        }

        expediente.Recibir(secretaria, Ahora);
        if (destino == EstadoExpediente.Recibido)
        {
            return (expediente, docente, presidente);
        }

        expediente.Derivar(null, secretaria, Ahora);
        if (destino == EstadoExpediente.Derivado)
        {
            return (expediente, docente, presidente);
        }

        expediente.Asignar(docente, presidente, Ahora);
        if (destino == EstadoExpediente.Asignado)
        {
            return (expediente, docente, presidente);
        }

        expediente.EmitirInformeEvaluacion(conforme ? ResultadosConformes() : ResultadosObservados(), docente, Ahora);
        if (destino == EstadoExpediente.EnVerificacionPresidente)
        {
            return (expediente, docente, presidente);
        }

        if (destino == EstadoExpediente.Observado)
        {
            expediente.VerificarInformeEvaluacion(true, null, null, presidente, Ahora);
            return (expediente, docente, presidente);
        }

        expediente.VerificarInformeEvaluacion(true, docente, null, presidente, Ahora);
        if (destino == EstadoExpediente.Aprobado)
        {
            return (expediente, docente, presidente);
        }

        expediente.EmitirConstancia("CONST-2026-001", secretaria, Ahora);
        return (expediente, docente, presidente);
    }

    [Fact]
    public void RN02_no_registra_si_no_cumple_la_duracion_minima()
    {
        var periodo = new PeriodoPractica(DateOnly.FromDateTime(Ahora).AddMonths(-1), null);

        Assert.Throws<ExcepcionDominio>(() =>
            Expediente.Registrar(UsuarioId.Nuevo(), "Empresa de Pruebas SAC", null, periodo, 3, Ahora));
    }

    [Fact]
    public void RN02_acepta_practica_en_curso_con_tres_meses()
    {
        var expediente = CrearEnBorrador(mesesDesdeInicio: 3);

        Assert.Equal(EstadoExpediente.Borrador, expediente.Estado);
    }

    [Fact]
    public void RN03_no_envia_un_expediente_incompleto()
    {
        var expediente = CrearEnBorrador();

        Assert.Throws<ExcepcionDominio>(() => expediente.Enviar(false, UsuarioId.Nuevo(), Ahora));
        Assert.Equal(EstadoExpediente.Borrador, expediente.Estado);
    }

    [Fact]
    public void Enviar_un_expediente_completo_lo_deja_presentado_y_fecha_la_presentacion()
    {
        var expediente = CrearEnBorrador();

        expediente.Enviar(true, UsuarioId.Nuevo(), Ahora);

        Assert.Equal(EstadoExpediente.Presentado, expediente.Estado);
        Assert.Equal(Ahora, expediente.FechaPresentacion);
    }

    [Fact]
    public void Derivar_antes_de_recibir_lanza_transicion_no_permitida()
    {
        var (expediente, _, _) = LlevarA(EstadoExpediente.Presentado);

        Assert.Throws<TransicionNoPermitidaExcepcion>(() => expediente.Derivar(null, UsuarioId.Nuevo(), Ahora));
    }

    [Fact]
    public void RN13_devolver_por_incompleto_exige_motivo_y_regresa_a_borrador()
    {
        var (expediente, _, _) = LlevarA(EstadoExpediente.Presentado);

        Assert.Throws<ExcepcionDominio>(() => expediente.DevolverPorIncompleto(" ", UsuarioId.Nuevo(), Ahora));

        expediente.DevolverPorIncompleto("Falta constancia de trabajo", UsuarioId.Nuevo(), Ahora);
        Assert.Equal(EstadoExpediente.Borrador, expediente.Estado);
    }

    [Fact]
    public void RN09_un_punto_observado_exige_item_y_justificacion()
    {
        Assert.Throws<ExcepcionDominio>(() =>
            ResultadoPunto.Crear(PuntoEstructuraId.Nuevo(), ResultadoPuntoValor.Observado, null, null));
    }

    [Fact]
    public void RN10_presidente_no_conforme_devuelve_al_mismo_docente_con_motivo()
    {
        var (expediente, _, presidente) = LlevarA(EstadoExpediente.EnVerificacionPresidente);

        Assert.Throws<ExcepcionDominio>(() => expediente.VerificarInformeEvaluacion(false, null, " ", presidente, Ahora));

        expediente.VerificarInformeEvaluacion(false, null, "Faltan evidencias", presidente, Ahora);
        Assert.Equal(EstadoExpediente.Asignado, expediente.Estado);
        Assert.Equal(EstadoVerificacion.Devuelto, expediente.InformeEvaluacionVigente!.EstadoVerificacion);
    }

    [Fact]
    public void RN10_informe_observado_conforme_para_el_presidente_pasa_a_observado()
    {
        var (expediente, _, presidente) = LlevarA(EstadoExpediente.EnVerificacionPresidente, conforme: false);

        expediente.VerificarInformeEvaluacion(true, null, null, presidente, Ahora);

        Assert.Equal(EstadoExpediente.Observado, expediente.Estado);
    }

    [Fact]
    public void RN14_aprobar_sin_docente_cofirmante_lanza_excepcion()
    {
        var (expediente, _, presidente) = LlevarA(EstadoExpediente.EnVerificacionPresidente);

        Assert.Throws<ExcepcionDominio>(() => expediente.VerificarInformeEvaluacion(true, null, null, presidente, Ahora));
    }

    [Fact]
    public void RN08_version_corregida_marca_el_expediente_como_reiterativo_y_lo_reasigna()
    {
        var (expediente, docente, _) = LlevarA(EstadoExpediente.Observado, conforme: false);

        Assert.False(expediente.EsReiterativo);
        expediente.PresentarVersionCorregida(
            "clave-v2", HuellaArchivo.CalcularDesde([9]), 100, docente, UsuarioId.Nuevo(), Ahora);

        Assert.True(expediente.EsReiterativo);
        Assert.Equal(EstadoExpediente.Asignado, expediente.Estado);
        Assert.Equal(1, expediente.Versiones.Count);
    }

    [Fact]
    public void RN14_no_emite_constancia_sin_aprobacion()
    {
        var (expediente, _, _) = LlevarA(EstadoExpediente.EnVerificacionPresidente);

        Assert.Throws<TransicionNoPermitidaExcepcion>(() => expediente.EmitirConstancia("CONST-001", UsuarioId.Nuevo(), Ahora));
    }

    [Fact]
    public void Flujo_completo_hasta_concluido()
    {
        var (expediente, _, _) = LlevarA(EstadoExpediente.Concluido);

        Assert.Equal(EstadoExpediente.Concluido, expediente.Estado);
        Assert.NotNull(expediente.Constancia);
        Assert.True(expediente.InformeAprobacion!.EstaCompleto);
        Assert.True(expediente.EventosDominio.Count >= 7);
    }
}
