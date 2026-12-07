using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class DevolucionPorNotificar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "devolucion_por_notificar",
                schema: "tramite",
                table: "expedientes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // Observados cuya devolucion aun no se registro despues de la ultima verificacion: quedan por notificar.
            migrationBuilder.Sql("""
                UPDATE tramite.expedientes e SET devolucion_por_notificar = true
                WHERE e.estado = 'Observado'
                  AND NOT EXISTS (
                      SELECT 1 FROM tramite.devoluciones d
                      WHERE d.expediente_id = e."Id"
                        AND d.fecha_notificacion >= COALESCE(
                            (SELECT max(r.fecha_hora) FROM tramite.registros_trazabilidad r
                             WHERE r.expediente_id = e."Id" AND r.estado_nuevo = 'Observado'), '-infinity'));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "devolucion_por_notificar",
                schema: "tramite",
                table: "expedientes");
        }
    }
}
