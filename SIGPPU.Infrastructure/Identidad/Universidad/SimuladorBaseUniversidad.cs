using Microsoft.EntityFrameworkCore;

namespace SIGPPU.Infrastructure.Identidad.Universidad;

// Simula la base de datos de estudiantes de la universidad mientras no haya acceso al sistema real. Solo se ejecuta en
// desarrollo: crea universidad.estudiantes si no existe y la llena si esta vacia. No forma parte de las migraciones de
// SIGPPU, porque esa base no es de SIGPPU (cambio #37).
// Codigos de prueba: el 2223010103 es real (su correo institucional existe); los demas son ficticios (1111111111 a
// 9999999999) y todos llevan el correo personal del autor, para que ningun correo llegue a un alumno real.
public static class SimuladorBaseUniversidad
{
    private const string Carrera = "Ingenieria de Sistemas";

    private static readonly EstudianteUniversidadFila[] Padron =
    [
        Fila("2223010103", "Marcelo Samuel", "Molina", "Vera", 7, 150, true, "2223010103@untels.edu.pe"),
        Fila("1111111111", "Ana", "Torres", "Lopez", 8, 160, true, "marcelo.molinavera2004@gmail.com"),
        Fila("2222222222", "Luis", "Garcia", "Diaz", 7, 150, true, "marcelo.molinavera2004@gmail.com"),
        // No cumple RN-17: ciclo 4.
        Fila("3333333333", "Maria", "Rojas", "Vega", 4, 90, true, "marcelo.molinavera2004@gmail.com"),
        // No cumple RN-17: 130 creditos.
        Fila("4444444444", "Pedro", "Quispe", "Mamani", 9, 130, true, "marcelo.molinavera2004@gmail.com"),
        Fila("5555555555", "Carla", "Fernandez", "Soto", 10, 180, true, "marcelo.molinavera2004@gmail.com"),
        // No cumple RN-17: ciclo 6 (debe ser mayor a 6), aunque tiene exactamente los 141 creditos minimos.
        Fila("6666666666", "Jorge", "Huaman", "Rios", 6, 141, true, "marcelo.molinavera2004@gmail.com"),
        // No esta matriculado.
        Fila("7777777777", "Sofia", "Castro", "Ponce", 8, 155, false, "marcelo.molinavera2004@gmail.com"),
        Fila("8888888888", "Rosa", "Paredes", "Luna", 8, 160, true, "marcelo.molinavera2004@gmail.com"),
        Fila("9999999999", "Diego", "Salazar", "Campos", 9, 170, true, "marcelo.molinavera2004@gmail.com"),
    ];

    public static async Task PrepararAsync(UniversidadDbContext contexto, CancellationToken cancelacion = default)
    {
        await contexto.Database.ExecuteSqlRawAsync(
            $"""
            CREATE SCHEMA IF NOT EXISTS {UniversidadDbContext.Esquema};
            CREATE TABLE IF NOT EXISTS {UniversidadDbContext.Esquema}.{UniversidadDbContext.Tabla} (
                codigo varchar(20) PRIMARY KEY,
                nombres varchar(200) NOT NULL,
                apellido_paterno varchar(200) NOT NULL,
                apellido_materno varchar(200) NOT NULL,
                carrera varchar(200) NOT NULL,
                ciclo_actual integer NOT NULL,
                creditos_aprobados integer NOT NULL,
                matriculado boolean NOT NULL,
                correo_institucional varchar(200) NULL
            );
            """,
            cancelacion);

        if (await contexto.Estudiantes.AnyAsync(cancelacion))
        {
            return;
        }

        foreach (var e in Padron)
        {
            await contexto.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO universidad.estudiantes
                    (codigo, nombres, apellido_paterno, apellido_materno, carrera, ciclo_actual, creditos_aprobados, matriculado, correo_institucional)
                VALUES ({e.Codigo}, {e.Nombres}, {e.ApellidoPaterno}, {e.ApellidoMaterno}, {e.Carrera}, {e.CicloActual},
                        {e.CreditosAprobados}, {e.Matriculado}, {e.CorreoInstitucional})
                """,
                cancelacion);
        }
    }

    private static EstudianteUniversidadFila Fila(
        string codigo, string nombres, string paterno, string materno, int ciclo, int creditos, bool matriculado, string correo) =>
        new()
        {
            Codigo = codigo, Nombres = nombres, ApellidoPaterno = paterno, ApellidoMaterno = materno, Carrera = Carrera,
            CicloActual = ciclo, CreditosAprobados = creditos, Matriculado = matriculado, CorreoInstitucional = correo,
        };
}
