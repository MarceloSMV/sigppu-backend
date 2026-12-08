using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class DevolucionPorNotificarSoloEnObservado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Cambio #47: la devolucion por notificar solo tiene sentido en Observado. Antes se podia presentar la
            // version corregida sin la notificacion y la marca quedaba activa en un expediente ya Asignado.
            migrationBuilder.Sql(
                "UPDATE tramite.expedientes SET devolucion_por_notificar = false " +
                "WHERE devolucion_por_notificar AND estado <> 'Observado';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
