using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class QuitarEscuela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "identidad",
                table: "secretarias");

            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "identidad",
                table: "estudiantes");

            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "identidad",
                table: "docentes");

            migrationBuilder.DropColumn(
                name: "escuela",
                schema: "configuracion",
                table: "comisiones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "identidad",
                table: "secretarias",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "identidad",
                table: "estudiantes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "identidad",
                table: "docentes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "escuela",
                schema: "configuracion",
                table: "comisiones",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
