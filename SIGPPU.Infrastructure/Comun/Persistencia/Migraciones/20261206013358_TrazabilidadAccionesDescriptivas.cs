using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class TrazabilidadAccionesDescriptivas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Cambio #34: las acciones genericas anteriores pasan a los textos descriptivos que escribe TrazabilidadObservador.
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Expediente registrado' WHERE accion = 'Registro';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Expediente enviado a Secretaría' WHERE accion = 'CambioEstado' AND estado_anterior = 'Borrador' AND estado_nuevo = 'Presentado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Devuelto por incompleto' WHERE accion = 'CambioEstado' AND estado_anterior = 'Presentado' AND estado_nuevo = 'Borrador';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Recibido por Secretaría' WHERE accion = 'CambioEstado' AND estado_anterior = 'Presentado' AND estado_nuevo = 'Recibido';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Derivado a la comisión' WHERE accion = 'CambioEstado' AND estado_anterior = 'Recibido' AND estado_nuevo = 'Derivado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Docente evaluador asignado' WHERE accion = 'CambioEstado' AND estado_anterior = 'Derivado' AND estado_nuevo = 'Asignado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Versión corregida presentada' WHERE accion = 'CambioEstado' AND estado_anterior = 'Observado' AND estado_nuevo = 'Asignado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Informe de evaluación emitido' WHERE accion = 'CambioEstado' AND estado_anterior = 'Asignado' AND estado_nuevo = 'EnVerificacionPresidente';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Evaluación devuelta al docente' WHERE accion = 'CambioEstado' AND estado_anterior = 'EnVerificacionPresidente' AND estado_nuevo = 'Asignado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Observaciones confirmadas' WHERE accion = 'CambioEstado' AND estado_anterior = 'EnVerificacionPresidente' AND estado_nuevo = 'Observado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Informe aprobado (doble firma)' WHERE accion = 'CambioEstado' AND estado_anterior = 'EnVerificacionPresidente' AND estado_nuevo = 'Aprobado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Constancia emitida' WHERE accion = 'CambioEstado' AND estado_anterior = 'Aprobado' AND estado_nuevo = 'Concluido';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Cambio de estado' WHERE accion = 'CambioEstado';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'Registro' WHERE accion = 'Expediente registrado';");
            migrationBuilder.Sql("UPDATE tramite.registros_trazabilidad SET accion = 'CambioEstado' WHERE accion <> 'Registro';");
        }
    }
}
