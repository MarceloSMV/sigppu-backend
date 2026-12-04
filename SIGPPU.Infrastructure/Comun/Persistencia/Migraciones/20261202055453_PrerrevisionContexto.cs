using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class PrerrevisionContexto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "prerrevision");

            migrationBuilder.CreateTable(
                name: "prerrevisiones",
                schema: "prerrevision",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_informe_id = table.Column<Guid>(type: "uuid", nullable: false),
                    modalidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    motivo_manual = table.Column<string>(type: "text", nullable: true),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    duracion_ms = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prerrevisiones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "incumplimientos",
                schema: "prerrevision",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    regla_id = table.Column<Guid>(type: "uuid", nullable: true),
                    origen = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ubicacion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    severidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    prerrevision_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incumplimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incumplimientos_prerrevisiones_prerrevision_id",
                        column: x => x.prerrevision_id,
                        principalSchema: "prerrevision",
                        principalTable: "prerrevisiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_incumplimientos_prerrevision_id",
                schema: "prerrevision",
                table: "incumplimientos",
                column: "prerrevision_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "incumplimientos",
                schema: "prerrevision");

            migrationBuilder.DropTable(
                name: "prerrevisiones",
                schema: "prerrevision");
        }
    }
}
