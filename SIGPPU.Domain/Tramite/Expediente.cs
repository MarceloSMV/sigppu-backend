using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite.Estados;
using SIGPPU.Domain.Tramite.Eventos;

namespace SIGPPU.Domain.Tramite;

public class Expediente : RaizAgregado<ExpedienteId>
{
    private readonly List<DocumentoExpediente> _documentos = [];
    private readonly List<VersionInforme> _versiones = [];
    private readonly List<Asignacion> _asignaciones = [];
    private readonly List<InformeEvaluacion> _informesEvaluacion = [];
    private readonly List<Devolucion> _devoluciones = [];

    public UsuarioId EstudianteId { get; private set; }
    public string EmpresaNombre { get; private set; } = string.Empty;
    public string? EmpresaRuc { get; private set; }
    public PeriodoPractica PeriodoPractica { get; private set; } = null!;
    public EstadoExpediente Estado { get; private set; }
    public bool EsReiterativo { get; private set; }
    public DateTime FechaRegistro { get; private set; }
    public DateTime? FechaPresentacion { get; private set; }
    public InformeAprobacion? InformeAprobacion { get; private set; }
    public Constancia? Constancia { get; private set; }
    public IReadOnlyList<DocumentoExpediente> Documentos => _documentos;
    public IReadOnlyList<VersionInforme> Versiones => _versiones;
    public IReadOnlyList<Asignacion> Asignaciones => _asignaciones;
    public IReadOnlyList<InformeEvaluacion> InformesEvaluacion => _informesEvaluacion;
    public IReadOnlyList<Devolucion> Devoluciones => _devoluciones;
    public UsuarioId? DocenteAsignadoId => _asignaciones.FirstOrDefault(a => a.Activa)?.DocenteId;
    public InformeEvaluacion? InformeEvaluacionVigente => _informesEvaluacion.LastOrDefault();

    private Expediente()
    {
    }

    public static Expediente Registrar(
        UsuarioId estudianteId,
        string empresaNombre,
        string? empresaRuc,
        PeriodoPractica periodoPractica,
        int duracionMinimaMeses,
        DateTime ahoraUtc)
    {
        if (string.IsNullOrWhiteSpace(empresaNombre))
        {
            throw new ExcepcionDominio("El nombre de la empresa es obligatorio.");
        }

        if (!periodoPractica.CumpleDuracionMinima(duracionMinimaMeses, DateOnly.FromDateTime(ahoraUtc)))
        {
            throw new ExcepcionDominio("La practica no acredita la duracion minima configurada (RN-02).");
        }

        var expediente = new Expediente
        {
            Id = ExpedienteId.Nuevo(),
            EstudianteId = estudianteId,
            EmpresaNombre = empresaNombre,
            EmpresaRuc = empresaRuc,
            PeriodoPractica = periodoPractica,
            Estado = EstadoExpediente.Borrador,
            EsReiterativo = false,
            FechaRegistro = ahoraUtc,
        };

        expediente.RegistrarEvento(new ExpedienteRegistradoEvento(expediente.Id, estudianteId, ahoraUtc));
        return expediente;
    }

    public void AdjuntarDocumento(TipoDocumento tipo, string claveArchivo, HuellaArchivo huella, string nombreOriginal, long tamanoBytes, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Borrador);

        _documentos.RemoveAll(d => d.Tipo == tipo);
        _documentos.Add(DocumentoExpediente.Crear(tipo, claveArchivo, huella, nombreOriginal, tamanoBytes, ahoraUtc));
    }

    public void RetirarDocumento(DocumentoExpedienteId documentoId)
    {
        ExigirEstadoActual(EstadoExpediente.Borrador);
        _documentos.RemoveAll(d => d.Id == documentoId);
    }

    public bool TieneDocumentosCompletos(IEnumerable<TipoDocumento> requisitosObligatorios) =>
        requisitosObligatorios.All(tipo => _documentos.Any(d => d.Tipo == tipo)) && _versiones.Count > 0;

    public void AdjuntarVersionInforme(string claveArchivo, HuellaArchivo huella, long tamanoBytes, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Borrador);
        _versiones.RemoveAll(v => v.Numero == 1);
        _versiones.Add(VersionInforme.Crear(1, claveArchivo, huella, tamanoBytes, ahoraUtc));
    }

    public void Enviar(bool documentosCompletos, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Borrador);

        if (!documentosCompletos)
        {
            throw new ExcepcionDominio("El expediente no esta completo (RN-03).");
        }

        FechaPresentacion = ahoraUtc;
        CambiarEstado(EstadoExpediente.Presentado, usuarioId, ahoraUtc);
    }

    public void DevolverPorIncompleto(string motivo, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Presentado);
        ExigirMotivo(motivo);
        CambiarEstado(EstadoExpediente.Borrador, usuarioId, ahoraUtc, motivo);
    }

    public void Recibir(UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Presentado);
        CambiarEstado(EstadoExpediente.Recibido, usuarioId, ahoraUtc);
    }

    public void Derivar(string? referenciaDocumental, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Recibido);
        CambiarEstado(EstadoExpediente.Derivado, usuarioId, ahoraUtc, referenciaDocumental);
    }

    public void Asignar(UsuarioId docenteId, UsuarioId usuarioId, DateTime ahoraUtc, bool fuePropuesta = false, string? motivo = null)
    {
        ExigirEstadoActual(EstadoExpediente.Derivado);
        _asignaciones.Add(Asignacion.Crear(docenteId, usuarioId, ahoraUtc, fuePropuesta, motivo));
        CambiarEstado(EstadoExpediente.Asignado, usuarioId, ahoraUtc);
    }

    public void EmitirInformeEvaluacion(IEnumerable<ResultadoPunto> resultados, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Asignado);

        if (DocenteAsignadoId != usuarioId)
        {
            throw new ExcepcionDominio("Solo el docente asignado puede emitir el informe de evaluacion.");
        }

        _informesEvaluacion.Add(InformeEvaluacion.Emitir(usuarioId, resultados, ahoraUtc));
        CambiarEstado(EstadoExpediente.EnVerificacionPresidente, usuarioId, ahoraUtc);
    }

    public void VerificarInformeEvaluacion(
        bool conforme, UsuarioId? docenteCofirmanteId, string? motivoNoConforme, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.EnVerificacionPresidente);
        var informe = _informesEvaluacion[^1];

        if (!conforme)
        {
            ExigirMotivo(motivoNoConforme ?? string.Empty);
            informe.MarcarDevuelto(motivoNoConforme!, ahoraUtc);
            CambiarEstado(EstadoExpediente.Asignado, usuarioId, ahoraUtc, motivoNoConforme);
            return;
        }

        informe.MarcarAceptado(ahoraUtc);

        if (informe.Resultado == ResultadoEvaluacion.Observado)
        {
            CambiarEstado(EstadoExpediente.Observado, usuarioId, ahoraUtc);
            return;
        }

        if (docenteCofirmanteId is null)
        {
            throw new ExcepcionDominio("La aprobacion requiere un docente cofirmante de la comision (RN-14).");
        }

        InformeAprobacion = InformeAprobacion.Emitir(usuarioId, ahoraUtc);
        InformeAprobacion.FirmarDocente(docenteCofirmanteId.Value, ahoraUtc);
        CambiarEstado(EstadoExpediente.Aprobado, usuarioId, ahoraUtc);
    }

    public void RegistrarDevolucion(DateTime fechaLimite, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Observado);
        _devoluciones.Add(Devolucion.Crear(ahoraUtc, fechaLimite, usuarioId));
    }

    public void MarcarAlertaDevolucionVencidaEnviada()
    {
        ExigirEstadoActual(EstadoExpediente.Observado);
        _devoluciones.LastOrDefault()?.MarcarAlertaVencimientoEnviada();
    }

    public void PresentarVersionCorregida(
        string claveArchivo, HuellaArchivo huella, long tamanoBytes, UsuarioId docenteId, UsuarioId usuarioId, DateTime ahoraUtc, string? motivoReasignacion = null)
    {
        ExigirEstadoActual(EstadoExpediente.Observado);
        EsReiterativo = true;

        var numero = _versiones.Count + 1;
        _versiones.Add(VersionInforme.Crear(numero, claveArchivo, huella, tamanoBytes, ahoraUtc));
        _asignaciones.Add(Asignacion.Crear(docenteId, usuarioId, ahoraUtc, fuePropuesta: motivoReasignacion is null, motivoReasignacion));
        CambiarEstado(EstadoExpediente.Asignado, usuarioId, ahoraUtc);
    }

    public void EmitirConstancia(string numero, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        ExigirEstadoActual(EstadoExpediente.Aprobado);

        if (InformeAprobacion is null || !InformeAprobacion.EstaCompleto)
        {
            throw new ExcepcionDominio("No existe un informe de aprobacion firmado (RN-14).");
        }

        Constancia = Constancia.Emitir(numero, usuarioId, ahoraUtc);
        CambiarEstado(EstadoExpediente.Concluido, usuarioId, ahoraUtc);
    }

    private void ExigirEstadoActual(EstadoExpediente esperado)
    {
        if (Estado != esperado)
        {
            throw new TransicionNoPermitidaExcepcion(Estado, esperado);
        }
    }

    private static void ExigirMotivo(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ExcepcionDominio("El motivo es obligatorio.");
        }
    }

    private void CambiarEstado(EstadoExpediente destino, UsuarioId usuarioId, DateTime ahoraUtc, string? motivo = null)
    {
        EstadoExpedienteFabrica.Obtener(Estado).ExigirTransicionValida(destino);

        var anterior = Estado;
        Estado = destino;
        RegistrarEvento(new CambioEstadoExpedienteEvento(Id, anterior, destino, usuarioId, ahoraUtc, motivo));
    }
}
