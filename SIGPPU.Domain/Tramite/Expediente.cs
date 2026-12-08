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

    // Observado y Secretaria aun no notifico la devolucion al estudiante. Separa "por notificar" de "en subsanacion" y
    // evita notificar dos veces las mismas observaciones (cambio #39).
    public bool DevolucionPorNotificar { get; private set; }
    public InformeAprobacion? InformeAprobacion { get; private set; }
    public Constancia? Constancia { get; private set; }

    // Cambio #59: memorandum de derivacion que la Secretaria carga al aceptar. Lo ven Secretaria, presidente y docente.
    public ArchivoMemorandum? Memorandum { get; private set; }
    public IReadOnlyList<DocumentoExpediente> Documentos => _documentos;
    public IReadOnlyList<VersionInforme> Versiones => _versiones;

    // D-28: no hay historial de versiones; solo existe el informe vigente (Numero = numero de entrega).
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

    // Fabrica. Solo se invoca desde RegistroExpedienteServicio, que verifica RN-04 (un expediente en tramite).
    // Cambio #30: el expediente ya no pide empresa ni RUC (constan en los documentos); se identifica por el estudiante.
    // RN-02 (duracion minima: meses u horas) la verifica Secretaria con la constancia de trabajo legalizada al recepcionar (D-27).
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

    // RN-03 (completitud) y D-29 (modifica RN-05: el formato del informe debe estar aprobado; la IA solo sugiere).
    // formato es null cuando el informe vigente aun no tiene prerrevision.
    public void Enviar(
        IEnumerable<TipoDocumento> requisitosObligatorios, ResultadoFormatoInforme? formato, UsuarioId usuarioId, DateTime ahoraUtc)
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

        if (!formato.FormatoAprobado)
        {
            throw new ExcepcionDominio(
                $"Tu informe aún tiene {formato.PuntosPendientes} punto(s) de formato por levantar. " +
                "Corrige, vuelve a cargarlo y repite la prerrevisión.");
        }

        FechaPresentacion = ahoraUtc;
        CambiarEstado(destino, usuarioId, ahoraUtc, null, t => new ExpedientePresentadoEvento(t, EstudianteId));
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

    // Aceptar (Secretaria) = verificar completitud (RF-13) y derivar a la comision (RF-14) en un solo paso, con el
    // memorandum de derivacion obligatorio (cambio #59). Es la unica forma de llegar a Derivado.
    // El estado actual da el camino (Presentado: Recibido y Derivado; Recibido: solo Derivado); cada paso queda en
    // trazabilidad (RN-13).
    public void Aceptar(ArchivoMemorandum memorandum, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destinos = EstadoActual.Aceptar();
        Memorandum = memorandum ?? throw new ExcepcionDominio("Adjunta el memorándum de derivación en PDF.");

        foreach (var destino in destinos)
        {
            CambiarEstado(destino, usuarioId, ahoraUtc, null, EventoDeAceptacion);
        }
    }

    // Cada paso de Aceptar publica el evento de su transicion: recibido o derivado.
    private EventoTransicionExpediente EventoDeAceptacion(TransicionExpediente t) => t.EstadoNuevo switch
    {
        EstadoExpediente.Recibido => new ExpedienteRecibidoEvento(t, EstudianteId),
        _ => new ExpedienteDerivadoEvento(t, EstudianteId),
    };

    // Informe que el estudiante somete a prerrevision de formato (RF-10 a RF-12, D-29): solo en Borrador.
    public VersionInforme InformeParaPrerrevision()
    {
        EstadoActual.SolicitarPrerrevision();
        return Informe ?? throw new ExcepcionDominio("Primero carga tu informe (.docx).");
    }

    // Informe sobre el que el docente pide sugerencias a la IA (cambio #21): solo mientras evalua.
    public VersionInforme InformeParaEvaluacion()
    {
        EstadoActual.SolicitarSugerenciaEvaluacion();
        return Informe ?? throw new ExcepcionDominio("El expediente no tiene informe.");
    }

    // Informe que la IA clasifica para sugerir docente (cambio #29): solo mientras el expediente espera asignacion.
    public VersionInforme InformeParaAsignacion()
    {
        if (!EstadoActual.EsperaAsignacion)
        {
            throw new ExcepcionDominio("La clasificación del informe solo se usa mientras el expediente espera asignación.");
        }

        return Informe ?? throw new ExcepcionDominio("El expediente no tiene informe.");
    }

    // RN-07: solo se asigna a un docente que integra la comision vigente.
    public void Asignar(UsuarioId docenteId, DocentesComision comision, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        var destino = EstadoActual.Asignar();
        comision.ExigirIntegrante(docenteId, "El docente no integra la comisión vigente (RN-07).");
        AsignarDocente(
            docenteId, destino, usuarioId, ahoraUtc, fuePropuesta: false, motivo: null,
            t => new ExpedienteAsignadoEvento(t, EstudianteId, docenteId));
    }

    // Cambio #49: el presidente retira el expediente al docente que lo tiene pendiente (Asignado) y se lo entrega a otro de
    // la comision vigente. Para el docente anterior es como si nunca se lo hubieran asignado: se eliminan sus
    // asignaciones (pierde el acceso) y el nuevo pasa a ser el responsable, tambien de las versiones corregidas (RN-08).
    // La trazabilidad conserva la reasignacion con su motivo (RN-13).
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

    // Solo una asignacion activa a la vez: la nueva reemplaza a la anterior (RF-15, RN-08).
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

    // El archivo solo va en una evaluacion conforme; en ese caso el docente ya firmo con su codigo (cambio #45).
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

    // Una evaluacion conforme lleva el informe de aprobacion del docente: al aprobarla, el presidente la firma en nombre
    // de la comision (su codigo ya se verifico) y quedan las dos firmas de RN-14 (cambio #45).
    public void VerificarInformeEvaluacion(bool conforme, string? motivoNoConforme, UsuarioId usuarioId, DateTime ahoraUtc)
    {
        // RN-10: el informe del docente solo produce efecto tras esta verificacion. Cada desenlace es una operacion
        // distinta del estado, que se consulta antes de modificar nada.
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

    // Factory de la version corregida + RN-08: el expediente reiterativo vuelve al mismo docente; si ese docente ya no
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

    // La version corregida solo se admite en Observado y despues de que la Secretaria notifico la devolucion
    // (cambio #47): antes, el estudiante aun no conoce las observaciones. El caso de uso lo verifica antes de guardar
    // el archivo, para no dejar archivos huerfanos.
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

    // RF-22 (cambio #45): la escuela entrego la constancia firmada a la Secretaria, que avisa al estudiante para que la
    // recoja; el expediente concluye.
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
    // RN-15: el estudiante ve solo su expediente; Secretaria y presidente, todos los de la escuela; el docente, los que
    // tiene o tuvo asignados. Para cualquier otro el expediente "no existe" (404).
    public bool EsVisiblePara(UsuarioId usuarioId, Rol rol) => rol switch
    {
        Rol.Estudiante => PerteneceA(usuarioId),
        Rol.Secretaria or Rol.Presidente => true,
        Rol.Docente => EsDocenteEvaluador(usuarioId) || _asignaciones.Any(a => a.DocenteId == usuarioId),
        _ => false,
    };

    public bool PerteneceA(UsuarioId estudianteId) => EstudianteId == estudianteId;

    // Cambio #59: el estudiante no ve el memorandum de derivacion.
    public ArchivoMemorandum? MemorandumVisiblePara(Rol rol) => rol == Rol.Estudiante ? null : Memorandum;

    public bool EsDocenteEvaluador(UsuarioId docenteId) => DocenteAsignadoId == docenteId;

    // Cambio #47: mientras la Secretaria no notifica la devolucion, el estudiante no conoce el resultado de la comision:
    // sigue viendo su expediente en verificacion, sin el estado Observado ni su registro en el historial.
    public bool ResultadoOcultoPara(Rol rol) =>
        rol == Rol.Estudiante && Estado == EstadoExpediente.Observado && DevolucionPorNotificar;

    public EstadoExpediente EstadoVisiblePara(Rol rol) =>
        ResultadoOcultoPara(rol) ? EstadoExpediente.EnVerificacionPresidente : Estado;

    // Cambio #49: la Secretaria y el presidente siempre ven al docente evaluador (el presidente lo necesita para
    // reasignar). El estudiante lo ve solo mientras corrige tras la notificacion de la devolucion: es a quien volvera su
    // version corregida. El docente no lo necesita (es el mismo).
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
    // hecho ocurrido (Observer). Toda transicion publica exactamente un evento, de ahi la trazabilidad (RN-13).
    private void CambiarEstado(
        EstadoExpediente destino, UsuarioId usuarioId, DateTime ahoraUtc, string? motivo,
        Func<TransicionExpediente, EventoTransicionExpediente> crearEvento)
    {
        var transicion = new TransicionExpediente(Id, Estado, destino, usuarioId, ahoraUtc, motivo);
        Estado = destino;
        RegistrarEvento(crearEvento(transicion));
    }
}
