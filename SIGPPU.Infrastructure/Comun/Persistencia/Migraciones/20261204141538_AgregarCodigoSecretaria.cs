using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarCodigoSecretaria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "codigo_secretaria",
                schema: "identidad",
                table: "secretarias",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_secretarias_codigo_secretaria",
                schema: "identidad",
                table: "secretarias",
                column: "codigo_secretaria",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_secretarias_codigo_secretaria",
                schema: "identidad",
                table: "secretarias");

            migrationBuilder.DropColumn(
                name: "codigo_secretaria",
                schema: "identidad",
                table: "secretarias");
        }
    }
}
