using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class RevisionIAPuntoGuia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "revision_ia",
                schema: "configuracion",
                table: "puntos_estructura",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Seccion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "revision_ia",
                schema: "configuracion",
                table: "puntos_estructura");
        }
    }
}
