using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class MemorandumDerivacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "memorandum_clave",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "memorandum_huella",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "memorandum_nombre",
                schema: "tramite",
                table: "expedientes",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "memorandum_tamano_bytes",
                schema: "tramite",
                table: "expedientes",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "memorandum_clave",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "memorandum_huella",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "memorandum_nombre",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "memorandum_tamano_bytes",
                schema: "tramite",
                table: "expedientes");
        }
    }
}
