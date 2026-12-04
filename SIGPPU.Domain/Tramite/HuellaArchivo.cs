using System.Security.Cryptography;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

public sealed record HuellaArchivo
{
    public string ValorHex { get; }

    public HuellaArchivo(string valorHex)
    {
        if (string.IsNullOrWhiteSpace(valorHex) || valorHex.Length != 64)
        {
            throw new ExcepcionDominio("La huella SHA-256 no es valida.");
        }

        ValorHex = valorHex.ToLowerInvariant();
    }

    public static HuellaArchivo CalcularDesde(byte[] contenido) =>
        new(Convert.ToHexStringLower(SHA256.HashData(contenido)));

    public override string ToString() => ValorHex;
}
