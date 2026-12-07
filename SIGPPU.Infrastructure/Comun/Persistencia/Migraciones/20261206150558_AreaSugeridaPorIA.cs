using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AreaSugeridaPorIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "area_sugerida_descripcion",
                schema: "prerrevision",
                table: "clasificaciones_informe",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "area_sugerida_nombre",
                schema: "prerrevision",
                table: "clasificaciones_informe",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "area_sugerida_descripcion",
                schema: "prerrevision",
                table: "clasificaciones_informe");

            migrationBuilder.DropColumn(
                name: "area_sugerida_nombre",
                schema: "prerrevision",
                table: "clasificaciones_informe");
        }
    }
}
