using System.Security.Cryptography;

namespace SIGPPU.Application.Identidad;

// Codigo numerico de 6 digitos para la verificacion del registro (RN-19) y la firma del informe de aprobacion
// (cambio #45), generado con un generador criptografico.
internal static class CodigosAleatorios
{
    public static string SeisDigitos() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
