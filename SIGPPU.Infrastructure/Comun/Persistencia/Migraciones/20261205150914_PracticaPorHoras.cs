using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class PracticaPorHoras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "horas_diarias_maximas",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.AddColumn<int>(
                name: "horas_minimas",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 300);

            migrationBuilder.AddColumn<int>(
                name: "practica_horas_diarias",
                schema: "tramite",
                table: "expedientes",
                type: "integer",
                nullable: false,
                defaultValue: 6);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "horas_diarias_maximas",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "horas_minimas",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "practica_horas_diarias",
                schema: "tramite",
                table: "expedientes");
        }
    }
}
