using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class BorradorEvaluacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "borradores_evaluacion",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    docente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_borradores_evaluacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "puntos_borrador_evaluacion",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    punto_estructura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resultado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    item_observacion_id = table.Column<Guid>(type: "uuid", nullable: true),
                    justificacion = table.Column<string>(type: "text", nullable: true),
                    asistido_por_ia = table.Column<bool>(type: "boolean", nullable: false),
                    borrador_evaluacion_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_puntos_borrador_evaluacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_puntos_borrador_evaluacion_borradores_evaluacion_borrador_e~",
                        column: x => x.borrador_evaluacion_id,
                        principalSchema: "tramite",
                        principalTable: "borradores_evaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_borradores_evaluacion_expediente_id_docente_id",
                schema: "tramite",
                table: "borradores_evaluacion",
                columns: new[] { "expediente_id", "docente_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_puntos_borrador_evaluacion_borrador_evaluacion_id",
                schema: "tramite",
                table: "puntos_borrador_evaluacion",
                column: "borrador_evaluacion_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "puntos_borrador_evaluacion",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "borradores_evaluacion",
                schema: "tramite");
        }
    }
}
