using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class InicialConfiguracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "configuracion");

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
                name: "comisiones",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    periodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    vigente = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comisiones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "guias_informe",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    vigente = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_guias_informe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "parametros_tramite",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    duracion_minima_meses = table.Column<int>(type: "integer", nullable: false),
                    plazo_subsanacion_dias_habiles = table.Column<int>(type: "integer", nullable: false),
                    tamano_maximo_mb = table.Column<int>(type: "integer", nullable: false),
                    requisitos_obligatorios = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parametros_tramite", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "items_observacion",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "integrantes_comision",
                schema: "configuracion",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    es_presidente = table.Column<bool>(type: "boolean", nullable: false),
                    comision_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_integrantes_comision", x => x.id);
                    table.ForeignKey(
                        name: "FK_integrantes_comision_comisiones_comision_id",
                        column: x => x.comision_id,
                        principalSchema: "configuracion",
                        principalTable: "comisiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "puntos_estructura",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    titulo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    obligatorio = table.Column<bool>(type: "boolean", nullable: false),
                    guia_informe_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_puntos_estructura", x => x.Id);
                    table.ForeignKey(
                        name: "FK_puntos_estructura_guias_informe_guia_informe_id",
                        column: x => x.guia_informe_id,
                        principalSchema: "configuracion",
                        principalTable: "guias_informe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reglas_prerrevision",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    parametros_json = table.Column<string>(type: "text", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    guia_informe_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reglas_prerrevision", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reglas_prerrevision_guias_informe_guia_informe_id",
                        column: x => x.guia_informe_id,
                        principalSchema: "configuracion",
                        principalTable: "guias_informe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_integrantes_comision_comision_id",
                schema: "configuracion",
                table: "integrantes_comision",
                column: "comision_id");

            migrationBuilder.CreateIndex(
                name: "IX_items_observacion_banco_observaciones_id",
                schema: "configuracion",
                table: "items_observacion",
                column: "banco_observaciones_id");

            migrationBuilder.CreateIndex(
                name: "IX_puntos_estructura_guia_informe_id",
                schema: "configuracion",
                table: "puntos_estructura",
                column: "guia_informe_id");

            migrationBuilder.CreateIndex(
                name: "IX_reglas_prerrevision_guia_informe_id",
                schema: "configuracion",
                table: "reglas_prerrevision",
                column: "guia_informe_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "integrantes_comision",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "items_observacion",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "parametros_tramite",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "puntos_estructura",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "reglas_prerrevision",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "comisiones",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "bancos_observaciones",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "guias_informe",
                schema: "configuracion");
        }
    }
}
