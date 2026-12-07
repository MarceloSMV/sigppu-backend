using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class InformeDocenteYFirmas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "docente_cofirmante_id",
                schema: "tramite",
                table: "informes_aprobacion");

            migrationBuilder.DropColumn(
                name: "numero",
                schema: "tramite",
                table: "constancias");

            migrationBuilder.RenameColumn(
                name: "fecha_emision",
                schema: "tramite",
                table: "constancias",
                newName: "fecha_aviso_recojo");

            migrationBuilder.RenameColumn(
                name: "emitida_por_id",
                schema: "tramite",
                table: "constancias",
                newName: "avisada_por_id");

            migrationBuilder.AddColumn<string>(
                name: "informe_docente_clave",
                schema: "tramite",
                table: "informes_evaluacion",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "informe_docente_huella",
                schema: "tramite",
                table: "informes_evaluacion",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "informe_docente_nombre",
                schema: "tramite",
                table: "informes_evaluacion",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "informe_docente_tamano_bytes",
                schema: "tramite",
                table: "informes_evaluacion",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha_firma_docente",
                schema: "tramite",
                table: "informes_aprobacion",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "docente_evaluador_id",
                schema: "tramite",
                table: "informes_aprobacion",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Aprobaciones anteriores al cambio #45: la firma del docente pasa a ser la del docente evaluador (el que
            // emitio la ultima evaluacion del expediente), con la fecha en que la emitio.
            migrationBuilder.Sql("""
                UPDATE tramite.informes_aprobacion a
                SET docente_evaluador_id = ev.docente_id, fecha_firma_docente = ev.fecha_emision
                FROM (
                    SELECT DISTINCT ON (expediente_id) expediente_id, docente_id, fecha_emision
                    FROM tramite.informes_evaluacion
                    ORDER BY expediente_id, fecha_emision DESC
                ) ev
                WHERE ev.expediente_id = a."ExpedienteId";
                """);

            migrationBuilder.CreateTable(
                name: "codigos_firma",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    referencia = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    expira = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    intentos_fallidos = table.Column<int>(type: "integer", nullable: false),
                    fecha_uso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    anulado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_codigos_firma", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_codigos_firma_referencia_usuario_id",
                schema: "identidad",
                table: "codigos_firma",
                columns: new[] { "referencia", "usuario_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "codigos_firma",
                schema: "identidad");

            migrationBuilder.DropColumn(
                name: "informe_docente_clave",
                schema: "tramite",
                table: "informes_evaluacion");

            migrationBuilder.DropColumn(
                name: "informe_docente_huella",
                schema: "tramite",
                table: "informes_evaluacion");

            migrationBuilder.DropColumn(
                name: "informe_docente_nombre",
                schema: "tramite",
                table: "informes_evaluacion");

            migrationBuilder.DropColumn(
                name: "informe_docente_tamano_bytes",
                schema: "tramite",
                table: "informes_evaluacion");

            migrationBuilder.DropColumn(
                name: "docente_evaluador_id",
                schema: "tramite",
                table: "informes_aprobacion");

            migrationBuilder.RenameColumn(
                name: "fecha_aviso_recojo",
                schema: "tramite",
                table: "constancias",
                newName: "fecha_emision");

            migrationBuilder.RenameColumn(
                name: "avisada_por_id",
                schema: "tramite",
                table: "constancias",
                newName: "emitida_por_id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha_firma_docente",
                schema: "tramite",
                table: "informes_aprobacion",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<Guid>(
                name: "docente_cofirmante_id",
                schema: "tramite",
                table: "informes_aprobacion",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "numero",
                schema: "tramite",
                table: "constancias",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
