using System.Net;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Npgsql;

namespace SIGPPU.SimuladorUniversidad;

// Pagina /agregarestudiantes para simular la base de datos de la universidad (la "caja negra" que SIGPPU
// solo lee). Permite AGREGAR un estudiante con todos sus datos y EDITAR solo su nombre y su correo. Es de libre acceso,
// por eso la API solo la publica en Development. No conoce nada de SIGPPU: trabaja directo sobre universidad.estudiantes.
public static class PadronUniversidadEndpoints
{
    public const string Ruta = "/agregarestudiantes";
    private const string Carrera = "Ingeniería de Sistemas";

    public static IEndpointRouteBuilder MapSimuladorUniversidad(this IEndpointRouteBuilder app, string cadenaConexion)
    {
        var fuente = NpgsqlDataSource.Create(cadenaConexion);

        app.MapGet(Ruta, async (HttpContext http) =>
        {
            var mensaje = http.Request.Query["mensaje"].ToString();
            var html = await GenerarPaginaAsync(fuente, mensaje);
            return Results.Content(html, "text/html; charset=utf-8");
        });

        app.MapPost(Ruta, async (HttpContext http) =>
        {
            var f = await http.Request.ReadFormAsync();
            var mensaje = await AgregarAsync(fuente, f);
            return Results.Redirect($"{Ruta}?mensaje={Uri.EscapeDataString(mensaje)}");
        });

        app.MapPost(Ruta + "/{codigo}", async (string codigo, HttpContext http) =>
        {
            var f = await http.Request.ReadFormAsync();
            var mensaje = await EditarAsync(fuente, codigo, f);
            return Results.Redirect($"{Ruta}?mensaje={Uri.EscapeDataString(mensaje)}");
        });

        return app;
    }

    private static async Task<string> AgregarAsync(NpgsqlDataSource fuente, IFormCollection f)
    {
        var codigo = f["codigo"].ToString().Trim();
        var nombres = f["nombres"].ToString().Trim();
        var paterno = f["apellidoPaterno"].ToString().Trim();
        var materno = f["apellidoMaterno"].ToString().Trim();
        var correo = f["correo"].ToString().Trim();

        if (codigo.Length is 0 or > 20 || !codigo.All(char.IsDigit))
            return "Error: el código debe tener solo dígitos (máximo 20).";
        if (nombres.Length == 0 || paterno.Length == 0)
            return "Error: los nombres y el apellido paterno son obligatorios.";
        if (!int.TryParse(f["ciclo"], out var ciclo) || ciclo is < 1 or > 14)
            return "Error: el ciclo debe ser un número entre 1 y 14.";
        if (!int.TryParse(f["creditos"], out var creditos) || creditos is < 0 or > 400)
            return "Error: los créditos deben ser un número entre 0 y 400.";
        if (correo.Length > 0 && !CorreoValido(correo))
            return "Error: el correo no es válido.";

        await using var comando = fuente.CreateCommand(
            """
            INSERT INTO universidad.estudiantes
                (codigo, nombres, apellido_paterno, apellido_materno, carrera, ciclo_actual, creditos_aprobados, matriculado, correo_institucional)
            VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9)
            ON CONFLICT (codigo) DO NOTHING
            """);
        comando.Parameters.AddWithValue(codigo);
        comando.Parameters.AddWithValue(nombres);
        comando.Parameters.AddWithValue(paterno);
        comando.Parameters.AddWithValue(materno);
        comando.Parameters.AddWithValue(Carrera);
        comando.Parameters.AddWithValue(ciclo);
        comando.Parameters.AddWithValue(creditos);
        comando.Parameters.AddWithValue(f["matriculado"].ToString() == "si");
        comando.Parameters.AddWithValue(correo.Length == 0 ? DBNull.Value : correo);

        return await comando.ExecuteNonQueryAsync() == 1
            ? $"Estudiante {codigo} agregado."
            : $"Error: ya existe un estudiante con el código {codigo}.";
    }

    // Solo nombre (nombres y apellidos) y correo; el resto de datos academicos no se edita aqui.
    private static async Task<string> EditarAsync(NpgsqlDataSource fuente, string codigo, IFormCollection f)
    {
        var nombres = f["nombres"].ToString().Trim();
        var paterno = f["apellidoPaterno"].ToString().Trim();
        var materno = f["apellidoMaterno"].ToString().Trim();
        var correo = f["correo"].ToString().Trim();

        if (nombres.Length == 0 || paterno.Length == 0)
            return "Error: los nombres y el apellido paterno son obligatorios.";
        if (correo.Length > 0 && !CorreoValido(correo))
            return "Error: el correo no es válido.";

        await using var comando = fuente.CreateCommand(
            """
            UPDATE universidad.estudiantes
            SET nombres = $2, apellido_paterno = $3, apellido_materno = $4, correo_institucional = $5
            WHERE codigo = $1
            """);
        comando.Parameters.AddWithValue(codigo);
        comando.Parameters.AddWithValue(nombres);
        comando.Parameters.AddWithValue(paterno);
        comando.Parameters.AddWithValue(materno);
        comando.Parameters.AddWithValue(correo.Length == 0 ? DBNull.Value : correo);

        return await comando.ExecuteNonQueryAsync() == 1
            ? $"Estudiante {codigo} actualizado."
            : $"Error: no existe el estudiante {codigo}.";
    }

    private static bool CorreoValido(string correo) =>
        correo.Length <= 200 && System.Net.Mail.MailAddress.TryCreate(correo, out var direccion) && direccion.Address == correo;

    private static async Task<string> GenerarPaginaAsync(NpgsqlDataSource fuente, string mensaje)
    {
        var html = new StringBuilder();
        html.Append("""
            <!DOCTYPE html>
            <html lang="es">
            <head><meta charset="utf-8"><title>Padrón simulado de la universidad</title></head>
            <body>
            <h1>Padrón simulado de la universidad</h1>
            <p>Herramienta de desarrollo: simula la base de datos de estudiantes de la universidad que SIGPPU solo lee.
            Los cambios no tocan las cuentas de SIGPPU.</p>
            """);

        if (mensaje.Length > 0)
        {
            html.Append($"<p><strong>{C(mensaje)}</strong></p>");
        }

        html.Append($"""
            <h2>Agregar estudiante</h2>
            <form method="post" action="{Ruta}">
              <p><label>Código <input name="codigo" required maxlength="20" pattern="[0-9]+"></label></p>
              <p><label>Nombres <input name="nombres" required maxlength="200"></label></p>
              <p><label>Apellido paterno <input name="apellidoPaterno" required maxlength="200"></label></p>
              <p><label>Apellido materno <input name="apellidoMaterno" maxlength="200"></label></p>
              <p><label>Ciclo <input name="ciclo" type="number" min="1" max="14" required></label></p>
              <p><label>Créditos aprobados <input name="creditos" type="number" min="0" max="400" required></label></p>
              <p><label><input name="matriculado" type="checkbox" value="si" checked> Matriculado</label></p>
              <p><label>Correo institucional <input name="correo" type="email" maxlength="200"></label></p>
              <p>Carrera: {C(Carrera)}</p>
              <button type="submit">Agregar</button>
            </form>

            <h2>Estudiantes del padrón</h2>
            <p>En cada fila solo se puede editar el nombre y el correo.</p>
            <table border="1" cellpadding="4">
            <tr><th>Código</th><th>Nombres</th><th>Apellido paterno</th><th>Apellido materno</th><th>Correo</th>
                <th>Ciclo</th><th>Créditos</th><th>Matriculado</th><th></th></tr>
            """);

        await using var comando = fuente.CreateCommand(
            """
            SELECT codigo, nombres, apellido_paterno, apellido_materno, correo_institucional, ciclo_actual, creditos_aprobados, matriculado
            FROM universidad.estudiantes ORDER BY codigo
            """);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            var codigo = lector.GetString(0);
            var formulario = $"f{C(codigo)}";
            html.Append($"""
                <tr>
                  <td>{C(codigo)}</td>
                  <td><input form="{formulario}" name="nombres" value="{C(lector.GetString(1))}" required></td>
                  <td><input form="{formulario}" name="apellidoPaterno" value="{C(lector.GetString(2))}" required></td>
                  <td><input form="{formulario}" name="apellidoMaterno" value="{C(lector.GetString(3))}"></td>
                  <td><input form="{formulario}" name="correo" type="email" value="{C(lector.IsDBNull(4) ? "" : lector.GetString(4))}" size="32"></td>
                  <td>{lector.GetInt32(5)}</td>
                  <td>{lector.GetInt32(6)}</td>
                  <td>{(lector.GetBoolean(7) ? "Sí" : "No")}</td>
                  <td><form id="{formulario}" method="post" action="{Ruta}/{Uri.EscapeDataString(codigo)}"><button type="submit">Guardar</button></form></td>
                </tr>
                """);
        }

        html.Append("</table></body></html>");
        return html.ToString();
    }

    private static string C(string texto) => WebUtility.HtmlEncode(texto);
}
