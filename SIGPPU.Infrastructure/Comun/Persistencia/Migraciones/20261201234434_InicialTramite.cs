using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class InicialTramite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "tramite");

            migrationBuilder.CreateTable(
                name: "expedientes",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    estudiante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    es_reiterativo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_registro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_presentacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    practica_fin = table.Column<DateOnly>(type: "date", nullable: true),
                    practica_inicio = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expedientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "registros_trazabilidad",
                schema: "tramite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    estado_nuevo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_hora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    detalle = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registros_trazabilidad", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expedientes",
                schema: "tramite");

            migrationBuilder.DropTable(
                name: "registros_trazabilidad",
                schema: "tramite");
        }
    }
}
