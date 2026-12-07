using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class QuitarBancoObservaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "items_observacion",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "bancos_observaciones",
                schema: "configuracion");

            migrationBuilder.DropColumn(
                name: "item_observacion_id",
                schema: "tramite",
                table: "resultados_punto");

            migrationBuilder.DropColumn(
                name: "item_observacion_id",
                schema: "tramite",
                table: "puntos_borrador_evaluacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "item_observacion_id",
                schema: "tramite",
                table: "resultados_punto",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "item_observacion_id",
                schema: "tramite",
                table: "puntos_borrador_evaluacion",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "bancos_observaciones",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    vigente = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bancos_observaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "items_observacion",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    banco_observaciones_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_items_observacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_items_observacion_bancos_observaciones_banco_observaciones_~",
                        column: x => x.banco_observaciones_id,
                        principalSchema: "configuracion",
                        principalTable: "bancos_observaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_items_observacion_banco_observaciones_id",
                schema: "configuracion",
                table: "items_observacion",
                column: "banco_observaciones_id");
        }
    }
}
