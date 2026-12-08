using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class QuitarPlazoSubsanacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "plazo_subsanacion_dias_habiles",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "alerta_vencimiento_enviada",
                schema: "tramite",
                table: "devoluciones");

            migrationBuilder.DropColumn(
                name: "fecha_limite",
                schema: "tramite",
                table: "devoluciones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "plazo_subsanacion_dias_habiles",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "alerta_vencimiento_enviada",
                schema: "tramite",
                table: "devoluciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_limite",
                schema: "tramite",
                table: "devoluciones",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
