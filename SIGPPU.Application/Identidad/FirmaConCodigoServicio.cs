using System.Security.Cryptography;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

// Como los codigos de registro, el de firma se envia en el momento y por SMTP directo: es un factor de autenticacion,
// no un aviso del tramite, y nunca pasa por la bandeja de salida (no se guarda en claro en la base).
public class FirmaConCodigoServicio(
    ICodigoFirmaRepositorio codigos,
    IConsultaUsuarios usuarios,
    IHashContrasenas hash,
    IServicioNotificaciones notificaciones,
    IRelojSistema reloj) : IFirmaConCodigo
{
    public async Task<CodigoFirmaEnviadoDto> EnviarCodigoAsync(
        UsuarioId usuarioId, Guid referencia, string proposito, CancellationToken cancelacion = default)
    {
        var usuario = await usuarios.ObtenerAsync(usuarioId, cancelacion)
            ?? throw new ExcepcionDominio("No se encontró tu cuenta.");

        foreach (var anterior in await codigos.ListarPendientesAsync(referencia, usuarioId, cancelacion))
        {
            anterior.Anular();
        }

        var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        codigos.Agregar(CodigoFirma.Crear(referencia, usuarioId, hash.Hash(codigo), reloj.UtcAhora));
        await codigos.GuardarCambiosAsync(cancelacion);

        var minutos = (int)CodigoFirma.Vigencia.TotalMinutes;
        try
        {
            await notificaciones.EnviarAsync(
                usuario.Correo,
                "SIGPPU: código de firma",
                $"Tu código para {proposito} es {codigo}. Vence en {minutos} minutos.\n\n" +
                "Si no lo solicitaste, ignora este mensaje: sin el código no se firma nada.",
                cancelacion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionServicioNoDisponible("No se pudo enviar el código de firma. Intenta de nuevo en unos minutos.", ex);
        }

        return new CodigoFirmaEnviadoDto(Enmascarar(usuario.Correo), minutos);
    }

    public async Task ExigirCodigoAsync(UsuarioId usuarioId, Guid referencia, string? codigo, CancellationToken cancelacion = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ExcepcionDominio("Ingresa el código de firma que te enviamos al correo.");
        }

        var vigente = (await codigos.ListarPendientesAsync(referencia, usuarioId, cancelacion)).FirstOrDefault()
            ?? throw new ExcepcionDominio("Solicita un código de firma para continuar.");

        if (!vigente.Verificar(codigo, hash.Verificar, reloj.UtcAhora))
        {
            await codigos.GuardarCambiosAsync(cancelacion);
            var restantes = CodigoFirma.IntentosMaximos - vigente.IntentosFallidos;
            throw new ExcepcionDominio(restantes > 0
                ? $"El código de firma es incorrecto. Te quedan {restantes} intento(s)."
                : "El código de firma es incorrecto y se agotaron sus intentos. Solicita uno nuevo.");
        }
    }

    private static string Enmascarar(string correo)
    {
        var arroba = correo.IndexOf('@');
        return arroba <= 2 ? "***" + correo[Math.Max(arroba, 0)..] : correo[..2] + new string('*', arroba - 2) + correo[arroba..];
    }
}
