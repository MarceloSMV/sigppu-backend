using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Tramite;

// Lee el archivo recibido respetando el tamano maximo configurado (parametro del tramite); corta la lectura
// en cuanto se pasa del limite para no cargar archivos enormes en memoria.
internal static class ArchivoSubido
{
    public static async Task<byte[]> LeerAsync(Stream contenido, IConsultaConfiguracion configuracion, CancellationToken cancelacion)
    {
        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");
        var limiteBytes = (long)parametros.TamanoMaximoMb * 1024 * 1024;

        using var memoria = new MemoryStream();
        var bufer = new byte[81920];
        int leidos;
        while ((leidos = await contenido.ReadAsync(bufer, cancelacion)) > 0)
        {
            if (memoria.Length + leidos > limiteBytes)
            {
                throw new ExcepcionArchivoDemasiadoGrande($"El archivo supera el tamano maximo permitido de {parametros.TamanoMaximoMb} MB.");
            }

            memoria.Write(bufer, 0, leidos);
        }

        return memoria.ToArray();
    }
}
