using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ExpedienteDocumentosYVersiones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "documentos_expediente",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    clave_archivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    huella = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    nombre_original = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    tamano_bytes = table.Column<long>(type: "bigint", nullable: false),
                    fecha_carga = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documentos_expediente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documentos_expediente_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "versiones_informe",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<int>(type: "integer", nullable: false),
                    clave_archivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    huella = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    tamano_bytes = table.Column<long>(type: "bigint", nullable: false),
                    fecha_presentacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versiones_informe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versiones_informe_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_documentos_expediente_expediente_id",
                schema: "tramite",
                table: "documentos_expediente",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_versiones_informe_expediente_id",
                schema: "tramite",
                table: "versiones_informe",
                column: "expediente_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "documentos_expediente",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "versiones_informe",
                schema: "tramite");

            migrationBuilder.DropColumn(
                name: "empresa_nombre",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "empresa_ruc",
                schema: "tramite",
                table: "expedientes");
        }
    }
}
