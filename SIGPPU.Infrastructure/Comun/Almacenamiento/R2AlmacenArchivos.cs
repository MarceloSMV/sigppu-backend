using Amazon.S3;
using Amazon.S3.Model;
using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Almacenamiento;

public class R2Opciones
{
    public const string Seccion = "R2";

    public string AccountId { get; set; } = string.Empty;

    public string Endpoint { get; set; } = string.Empty;

    public string AccessKeyId { get; set; } = string.Empty;

    public string SecretAccessKey { get; set; } = string.Empty;

    public string Bucket { get; set; } = string.Empty;
}

public class R2AlmacenArchivos(IAmazonS3 cliente, string bucket) : IAlmacenArchivos
{
    public async Task GuardarAsync(string clave, Stream contenido, CancellationToken cancelacion = default)
    {
        await cliente.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = clave,
            InputStream = contenido,
            // R2 no admite la firma por fragmentos (streaming SigV4) del SDK de AWS: responde 501.
            UseChunkEncoding = false,
            DisablePayloadSigning = true,
        }, cancelacion);
    }

    public async Task<Stream> AbrirAsync(string clave, CancellationToken cancelacion = default)
    {
        var respuesta = await cliente.GetObjectAsync(bucket, clave, cancelacion);
        return respuesta.ResponseStream;
    }

    public Task<string> ObtenerUrlTemporalAsync(string clave, TimeSpan vigencia, CancellationToken cancelacion = default)
    {
        var url = cliente.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = bucket,
            Key = clave,
            Expires = DateTime.UtcNow.Add(vigencia),
            Verb = HttpVerb.GET,
        });

        return Task.FromResult(url);
    }

    public async Task EliminarAsync(string clave, CancellationToken cancelacion = default)
    {
        await cliente.DeleteObjectAsync(bucket, clave, cancelacion);
    }
}
