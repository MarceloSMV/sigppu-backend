using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Contratos;

// Correo enmascarado al que se envio el codigo (p. ej. "ma*****@gmail.com").
public record CodigoFirmaEnviadoDto(string Correo, int VigenciaMinutos);

// Contrato publicado por Identidad (cambio #45): firma con un codigo de 6 digitos enviado al correo del usuario.
// Referencia: identificador de lo que se firma (Identidad no conoce su tipo).
public interface IFirmaConCodigo
{
    // Anula los codigos anteriores del usuario para esa referencia, genera uno nuevo y lo envia a su correo.
    Task<CodigoFirmaEnviadoDto> EnviarCodigoAsync(UsuarioId usuarioId, Guid referencia, string proposito, CancellationToken cancelacion = default);

    // Rechaza (422) si falta el codigo, si vencio o si es incorrecto; el intento fallido queda guardado. Si es correcto lo
    // marca como usado en la unidad de trabajo actual: se confirma junto con la operacion que se firma.
    Task ExigirCodigoAsync(UsuarioId usuarioId, Guid referencia, string? codigo, CancellationToken cancelacion = default);
}
