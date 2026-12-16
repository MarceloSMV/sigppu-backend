using System.Security.Cryptography;

namespace SIGPPU.Application.Identidad;

internal static class CodigosAleatorios
{
    public static string SeisDigitos() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
