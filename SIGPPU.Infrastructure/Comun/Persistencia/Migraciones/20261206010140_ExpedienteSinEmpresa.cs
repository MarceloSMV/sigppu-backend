using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ExpedienteSinEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "empresa_nombre",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "empresa_ruc",
                schema: "tramite",
                table: "expedientes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "empresa_nombre",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "empresa_ruc",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }
    }
}
