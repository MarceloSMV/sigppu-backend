using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class EvaluacionAprobacionYDevolucion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "constancias",
                schema: "tramite",
                columns: table => new
                {
                    ExpedienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_emision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    emitida_por_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_constancias", x => x.ExpedienteId);
                    table.ForeignKey(
                        name: "FK_constancias_expedientes_ExpedienteId",
                        column: x => x.ExpedienteId,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "devoluciones",
                schema: "tramite",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_notificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_limite = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    notificada_por_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_devoluciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_devoluciones_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "informes_aprobacion",
                schema: "tramite",
                columns: table => new
                {
                    ExpedienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    presidente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_firma_presidente = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    docente_cofirmante_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_firma_docente = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_informes_aprobacion", x => x.ExpedienteId);
                    table.ForeignKey(
                        name: "FK_informes_aprobacion_expedientes_ExpedienteId",
                        column: x => x.ExpedienteId,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "informes_evaluacion",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    docente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resultado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_emision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado_verificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    motivo_devolucion = table.Column<string>(type: "text", nullable: true),
                    fecha_verificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_informes_evaluacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_informes_evaluacion_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "tramite",
                        principalTable: "expedientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "resultados_punto",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    punto_estructura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resultado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    item_observacion_id = table.Column<Guid>(type: "uuid", nullable: true),
                    justificacion = table.Column<string>(type: "text", nullable: true),
                    informe_evaluacion_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resultados_punto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_resultados_punto_informes_evaluacion_informe_evaluacion_id",
                        column: x => x.informe_evaluacion_id,
                        principalSchema: "tramite",
                        principalTable: "informes_evaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_devoluciones_expediente_id",
                schema: "tramite",
                table: "devoluciones",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_informes_evaluacion_expediente_id",
                schema: "tramite",
                table: "informes_evaluacion",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_resultados_punto_informe_evaluacion_id",
                schema: "tramite",
                table: "resultados_punto",
                column: "informe_evaluacion_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "constancias",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "devoluciones",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "informes_aprobacion",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "resultados_punto",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "informes_evaluacion",
                schema: "tramite");
        }
    }
}
