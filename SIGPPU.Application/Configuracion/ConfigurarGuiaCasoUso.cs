using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion;

public record PuntoEstructuraPeticion(
    string Codigo, string Titulo, int Orden, bool Obligatorio, RevisionIAPunto RevisionIA = RevisionIAPunto.Seccion);

public record ReglaPrerrevisionPeticion(string Codigo, string Tipo, string ParametrosJson, bool Activa);

public record ConfigurarGuiaPeticion(
    string Version,
    IReadOnlyList<PuntoEstructuraPeticion> Puntos,
    IReadOnlyList<ReglaPrerrevisionPeticion> Reglas);

public class ConfigurarGuiaCasoUso(IGuiaRepositorio guias)
{
    public async Task<GuiaInformeId> EjecutarAsync(ConfigurarGuiaPeticion peticion, CancellationToken cancelacion = default)
    {
        var anterior = await guias.BuscarVigenteAsync(cancelacion);
        anterior?.MarcarNoVigente();

        var puntos = peticion.Puntos.Select(p => PuntoEstructura.Crear(p.Codigo, p.Titulo, p.Orden, p.Obligatorio, p.RevisionIA));
        var reglas = peticion.Reglas.Select(r => ReglaPrerrevision.Crear(r.Codigo, r.Tipo, r.ParametrosJson, r.Activa));

        var nueva = GuiaInforme.Registrar(peticion.Version, puntos, reglas);
        await guias.AgregarAsync(nueva, cancelacion);
        await guias.GuardarCambiosAsync(cancelacion);

        return nueva.Id;
    }
}
