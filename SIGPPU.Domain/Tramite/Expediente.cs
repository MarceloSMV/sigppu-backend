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
    public EstadoExpediente Estado { get; private set; }
    public bool EsReiterativo { get; private set; }
    public DateTime FechaRegistro { get; private set; }
    public DateTime? FechaPresentacion { get; private set; }
    public bool DevolucionPorNotificar { get; private set; }
    public InformeAprobacion? InformeAprobacion { get; private set; }
    public Constancia? Constancia { get; private set; }
    public ArchivoMemorandum? Memorandum { get; private set; }
    public IReadOnlyList<DocumentoExpediente> Documentos => _documentos;
    public IReadOnlyList<VersionInforme> Versiones => _versiones;

    public VersionInforme? Informe => _versiones.LastOrDefault();
    public IReadOnlyList<Asignacion> Asignaciones => _asignaciones;
    public IReadOnlyList<InformeEvaluacion> InformesEvaluacion => _informesEvaluacion;
    public IReadOnlyList<Devolucion> Devoluciones => _devoluciones;
    // Las colecciones se cargan desde la base sin orden garantizado: lo "vigente" se decide por fecha, nunca por posicion.
    public UsuarioId? DocenteAsignadoId => _asignaciones.Where(a => a.Activa).MaxBy(a => a.Fecha)?.DocenteId;
    public InformeEvaluacion? InformeEvaluacionVigente => _informesEvaluacion.MaxBy(i => i.FechaEmision);
    public Devolucion? DevolucionVigente => _devoluciones.MaxBy(d => d.FechaNotificacion);

    private Expediente()
    {
    }

    // Factory: metodo de fabrica que crea el expediente. Solo se invoca desde RegistroExpedienteServicio.
    internal static Expediente Registrar(UsuarioId estudianteId, DateTime ahoraUtc)
    {
        var expediente = new Expediente
        {
            Id = ExpedienteId.Nuevo(),
            EstudianteId = estudianteId,
            Estado = EstadoExpediente.Borrador,
            EsReiterativo = false,
            FechaRegistro = ahoraUtc,
        };

        expediente.RegistrarEvento(new ExpedienteRegistradoEvento(expediente.Id, estudianteId, ahoraUtc));
        return expediente;
    }

    public DocumentoExpediente? AdjuntarDocumento(
        TipoDocumento tipo, string claveArchivo, HuellaArchivo huella, string nombreOriginal, long tamanoBytes, DateTime ahoraUtc)
    {
        EstadoActual.EditarArchivos();

        var reemplazado = _documentos.FirstOrDefault(d => d.Tipo == tipo);
        if (reemplazado is not null)
        {
            _documentos.Remove(reemplazado);
        }

        _documentos.Add(DocumentoExpediente.Crear(tipo, claveArchivo, huella, nombreOriginal, tamanoBytes, ahoraUtc));
        return reemplazado;
    }

    public void RetirarDocumento(DocumentoExpedienteId documentoId)
    {
        EstadoActual.EditarArchivos();
        _documentos.RemoveAll(d => d.Id == documentoId);
    }

    public bool TieneDocumentosCompletos(IEnumerable<TipoDocumento> requisitosObligatorios) =>
        requisitosObligatorios.All(tipo => _documentos.Any(d => d.Tipo == tipo)) && _versiones.Count > 0;

    public VersionInforme? AdjuntarVersionInforme(string claveArchivo, HuellaArchivo huella, long tamanoBytes, DateTime ahoraUtc)
    {
        EstadoActual.EditarArchivos();
        var reemplazado = Informe;
        var numero = reemplazado?.Numero ?? 1;
        _versiones.Clear();
        _versiones.Add(VersionInforme.Crear(numero, claveArchivo, huella, tamanoBytes, ahoraUtc));
        return reemplazado;
    }

    public void Enviar(
        IEnumerable<TipoDocumento> requisitosObligatorios, ResultadoFormatoInforme? formato, bool confirmaFormato,
        UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.Enviar();

        if (!TieneDocumentosCompletos(requisitosObligatorios))
        {
            throw new ExcepcionDominio("El expediente no está completo (RN-03).");
        }

        if (formato is null)
        {
            throw new ExcepcionDominio("Antes de enviar, realiza la prerrevisión de tu informe.");
        }

        if (!formato.FormatoAprobado && !confirmaFormato)
        {
            throw new ExcepcionDominio(
                $"Tu informe tiene {formato.PuntosPendientes} punto(s) de formato observados por la prerrevisión. " +
                "Corrígelos o confirma el formato del documento para enviarlo.");
        }

        var observacion = formato.FormatoAprobado
            ? null
            : $"Enviado con {formato.PuntosPendientes} punto(s) de formato observados por la prerrevisión; " +
              "el estudiante confirmó el formato del documento.";

        FechaPresentacion = ahoraUtc;
        CambiarEstado(destino, usuarioId, ahoraUtc, observacion, t => new ExpedientePresentadoEvento(t, EstudianteId));
    }

    public void DevolverPorIncompleto(string motivo, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.DevolverPorIncompleto();
        ExigirMotivo(motivo);
        CambiarEstado(destino, usuarioId, ahoraUtc, motivo, t => new ExpedienteDevueltoPorIncompletoEvento(t, EstudianteId));
    }

    public void Recibir(UsuarioId usuarioId, DateTime ahoraUtc)
    {
        CambiarEstado(EstadoActual.Recibir(), usuarioId, ahoraUtc, null, t => new ExpedienteRecibidoEvento(t, EstudianteId));
    }

    public void Aceptar(ArchivoMemorandum memorandum, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destinos = EstadoActual.Aceptar();
        Memorandum = memorandum ?? throw new ExcepcionDominio("Adjunta el memorándum de derivación en PDF.");

        foreach (var destino in destinos)
        {
            CambiarEstado(destino, usuarioId, ahoraUtc, null, EventoDeAceptacion);
        }
    }

    private EventoTransicionExpediente EventoDeAceptacion(TransicionExpediente t) => t.EstadoNuevo switch
    {
        EstadoExpediente.Recibido => new ExpedienteRecibidoEvento(t, EstudianteId),
        _ => new ExpedienteDerivadoEvento(t, EstudianteId),
    };

    public VersionInforme InformeParaPrerrevision()
    {
        EstadoActual.SolicitarPrerrevision();
        return Informe ?? throw new ExcepcionDominio("Primero carga tu informe (.docx).");
    }

    public VersionInforme InformeParaEvaluacion()
    {
        EstadoActual.SolicitarSugerenciaEvaluacion();
        return Informe ?? throw new ExcepcionDominio("El expediente no tiene informe.");
    }

    public VersionInforme InformeParaAsignacion()
    {
        if (!EstadoActual.EsperaAsignacion)
        {
            throw new ExcepcionDominio("La clasificación del informe solo se usa mientras el expediente espera asignación.");
        }

        return Informe ?? throw new ExcepcionDominio("El expediente no tiene informe.");
    }

    public void Asignar(UsuarioId docenteId, DocentesComision comision, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.Asignar();
        comision.ExigirIntegrante(docenteId, "El docente no integra la comisión vigente (RN-07).");
        AsignarDocente(
            docenteId, destino, usuarioId, ahoraUtc, fuePropuesta: false, motivo: null,
            t => new ExpedienteAsignadoEvento(t, EstudianteId, docenteId));
    }

    public UsuarioId Reasignar(
        UsuarioId docenteNuevoId, DocentesComision comision, string motivo, string detalleTrazabilidad, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.Reasignar();
        var docenteAnteriorId = DocenteAsignadoId
            ?? throw new ExcepcionDominio("El expediente no tiene un docente asignado.");
        ExigirMotivo(motivo);
        if (docenteNuevoId == docenteAnteriorId)
        {
            throw new ExcepcionDominio("Elige un docente distinto del que tiene el expediente.");
        }

        comision.ExigirIntegrante(docenteNuevoId, "El docente no integra la comisión vigente (RN-07).");

        _asignaciones.RemoveAll(a => a.DocenteId == docenteAnteriorId);
        foreach (var anterior in _asignaciones.Where(a => a.Activa))
        {
            anterior.Desactivar();
        }

        _asignaciones.Add(Asignacion.Crear(docenteNuevoId, usuarioId, ahoraUtc, fuePropuesta: false, motivo.Trim()));
        CambiarEstado(
            destino, usuarioId, ahoraUtc, detalleTrazabilidad,
            t => new ExpedienteReasignadoEvento(t, EstudianteId, docenteAnteriorId, docenteNuevoId, motivo.Trim()));
        return docenteAnteriorId;
    }

    private void AsignarDocente(
        UsuarioId docenteId, EstadoExpediente destino, UsuarioId usuarioId, DateTime ahoraUtc, bool fuePropuesta, string? motivo,
        Func<TransicionExpediente, EventoTransicionExpediente> crearEvento)
    {
        foreach (var anterior in _asignaciones.Where(a => a.Activa))
        {
            anterior.Desactivar();
        }

        _asignaciones.Add(Asignacion.Crear(docenteId, usuarioId, ahoraUtc, fuePropuesta, motivo));
        CambiarEstado(destino, usuarioId, ahoraUtc, null, crearEvento);
    }

    public void EmitirInformeEvaluacion(
        IEnumerable<ResultadoPunto> resultados, ArchivoInformeDocente? informeDocente, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.EmitirInformeEvaluacion();

        if (!EsDocenteEvaluador(usuarioId))
        {
            throw new ExcepcionDominio("Solo el docente asignado puede emitir el informe de evaluacion.");
        }

        _informesEvaluacion.Add(InformeEvaluacion.Emitir(usuarioId, resultados, informeDocente, ahoraUtc));
        CambiarEstado(destino, usuarioId, ahoraUtc, null, t => new InformeEvaluacionEmitidoEvento(t, EstudianteId));
    }

    public void VerificarInformeEvaluacion(bool conforme, string? motivoNoConforme, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        if (!conforme)
        {
            var devuelto = EstadoActual.DevolverEvaluacionAlDocente();
            ExigirMotivo(motivoNoConforme ?? string.Empty);
            var informeDevuelto = InformeEvaluacionVigente!;
            informeDevuelto.MarcarDevuelto(motivoNoConforme!, ahoraUtc);
            CambiarEstado(
                devuelto, usuarioId, ahoraUtc, motivoNoConforme,
                t => new EvaluacionDevueltaAlDocenteEvento(t, EstudianteId, informeDevuelto.DocenteId));
            return;
        }

        if (InformeEvaluacionVigente?.Resultado == ResultadoEvaluacion.Observado)
        {
            var observado = EstadoActual.ConfirmarObservaciones();
            InformeEvaluacionVigente.MarcarAceptado(ahoraUtc);
            DevolucionPorNotificar = true;
            CambiarEstado(observado, usuarioId, ahoraUtc, null, t => new ExpedienteObservadoEvento(t, EstudianteId));
            return;
        }

        var aprobado = EstadoActual.Aprobar();
        var evaluacion = InformeEvaluacionVigente!;
        evaluacion.MarcarAceptado(ahoraUtc);
        InformeAprobacion = InformeAprobacion.Firmar(evaluacion.DocenteId, evaluacion.FechaEmision, usuarioId, ahoraUtc);
        CambiarEstado(aprobado, usuarioId, ahoraUtc, null, t => new ExpedienteAprobadoEvento(t, EstudianteId, evaluacion.DocenteId));
    }

    public void RegistrarDevolucion(UsuarioId usuarioId, DateTime ahoraUtc)
    {
        EstadoActual.GestionarDevolucion();
        if (!DevolucionPorNotificar)
        {
            throw new ExcepcionDominio("La devolución de estas observaciones ya fue notificada al estudiante.");
        }

        DevolucionPorNotificar = false;
        _devoluciones.Add(Devolucion.Crear(ahoraUtc, usuarioId));
        RegistrarEvento(new DevolucionRegistradaEvento(Id, EstudianteId, ahoraUtc, usuarioId, DocenteAsignadoId));
    }

    // Factory de la version corregida: el expediente reiterativo vuelve al mismo docente; si ese docente ya no
    // integra la comision vigente, se exige otro docente que si la integre y se deja el motivo de la reasignacion.
    public VersionInforme? PresentarVersionCorregida(
        string claveArchivo, HuellaArchivo huella, long tamanoBytes, DocentesComision comision, UsuarioId? docenteAlternativoId,
        UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = ExigirVersionCorregidaAdmitida();
        var (docenteId, motivoReasignacion) = DocenteParaVersionCorregida(comision, docenteAlternativoId);
        EsReiterativo = true;

        var reemplazado = Informe;
        var numero = (reemplazado?.Numero ?? 0) + 1;
        _versiones.Clear();
        _versiones.Add(VersionInforme.Crear(numero, claveArchivo, huella, tamanoBytes, ahoraUtc));
        AsignarDocente(
            docenteId, destino, usuarioId, ahoraUtc, fuePropuesta: motivoReasignacion is null, motivoReasignacion,
            t => new VersionCorregidaPresentadaEvento(t, EstudianteId, docenteId, numero));
        return reemplazado;
    }

    public EstadoExpediente ExigirVersionCorregidaAdmitida()
    {
        var destino = EstadoActual.PresentarVersionCorregida();
        if (DevolucionPorNotificar)
        {
            throw new ExcepcionDominio(
                "Aún no puedes presentar una versión corregida: la Secretaría de la Escuela todavía no te notificó las observaciones.");
        }

        return destino;
    }

    private (UsuarioId Docente, string? Motivo) DocenteParaVersionCorregida(DocentesComision comision, UsuarioId? docenteAlternativoId)
    {
        var docenteAnterior = DocenteAsignadoId
            ?? throw new ExcepcionDominio("El expediente no tiene un docente asignado.");

        if (comision.Integra(docenteAnterior))
        {
            return (docenteAnterior, null);
        }

        if (docenteAlternativoId is not { } alternativo)
        {
            throw new ExcepcionDominio(
                "El docente anterior ya no integra la comisión vigente; el presidente debe asignar otro (RN-08).");
        }

        comision.ExigirIntegrante(alternativo, "El docente alternativo no integra la comisión vigente (RN-07).");
        return (alternativo, "El docente anterior ya no integra la comisión vigente (RN-08).");
    }

    public void NotificarRecojoConstancia(UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.NotificarRecojoConstancia();

        if (InformeAprobacion is null)
        {
            throw new ExcepcionDominio("No existe un informe de aprobacion firmado (RN-14).");
        }

        Constancia = Constancia.AvisarRecojo(usuarioId, ahoraUtc);
        CambiarEstado(destino, usuarioId, ahoraUtc, null, t => new RecojoConstanciaNotificadoEvento(t, EstudianteId));
    }

    // Patron State: el objeto estado correspondiente al estado persistido. Toda operacion le pregunta primero si la
    // admite y a que estado lleva; no hay comparaciones con el enum fuera de las clases de estado.
    public bool EsVisiblePara(UsuarioId usuarioId, Rol rol) => rol switch
    {
        Rol.Estudiante => PerteneceA(usuarioId),
        Rol.Secretaria or Rol.Presidente => true,
        Rol.Docente => EsDocenteEvaluador(usuarioId) || _asignaciones.Any(a => a.DocenteId == usuarioId),
        _ => false,
    };

    public bool PerteneceA(UsuarioId estudianteId) => EstudianteId == estudianteId;

    public ArchivoMemorandum? MemorandumVisiblePara(Rol rol) => rol == Rol.Estudiante ? null : Memorandum;

    public bool EsDocenteEvaluador(UsuarioId docenteId) => DocenteAsignadoId == docenteId;

    public bool ResultadoOcultoPara(Rol rol) =>
        rol == Rol.Estudiante && Estado == EstadoExpediente.Observado && DevolucionPorNotificar;

    public EstadoExpediente EstadoVisiblePara(Rol rol) =>
        ResultadoOcultoPara(rol) ? EstadoExpediente.EnVerificacionPresidente : Estado;

    public UsuarioId? DocenteEvaluadorVisiblePara(Rol rol) => rol switch
    {
        Rol.Secretaria or Rol.Presidente => DocenteAsignadoId,
        Rol.Estudiante when Estado == EstadoExpediente.Observado && !DevolucionPorNotificar => DocenteAsignadoId,
        _ => null,
    };

    private IEstadoExpediente EstadoActual => EstadoExpedienteFabrica.Obtener(Estado);

    private static void ExigirMotivo(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ExcepcionDominio("El motivo es obligatorio.");
        }
    }

    // El destino siempre lo decidio el estado actual; aqui se aplica y se publica el evento de dominio especifico del
    // hecho ocurrido (Observer). Toda transicion publica exactamente un evento, de ahi la trazabilidad.
    private void CambiarEstado(
        EstadoExpediente destino, UsuarioId usuarioId, DateTime ahoraUtc, string? motivo,
        Func<TransicionExpediente, EventoTransicionExpediente> crearEvento)
    {
        var transicion = new TransicionExpediente(Id, Estado, destino, usuarioId, ahoraUtc, motivo);
        Estado = destino;
        RegistrarEvento(crearEvento(transicion));
    }
}
