using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AreasEspecializacionYClasificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "areas_especializacion",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_areas_especializacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clasificaciones_informe",
                schema: "prerrevision",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_informe_id = table.Column<Guid>(type: "uuid", nullable: false),
                    area_principal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    area_secundaria = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    justificacion = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                    origen = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    area_principal_ia = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    area_secundaria_ia = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clasificaciones_informe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "perfiles_docente",
                schema: "configuracion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    docente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    areas = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfiles_docente", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_areas_especializacion_codigo",
                schema: "configuracion",
                table: "areas_especializacion",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_clasificaciones_informe_version_informe_id",
                schema: "prerrevision",
                table: "clasificaciones_informe",
                column: "version_informe_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_perfiles_docente_docente_id",
                schema: "configuracion",
                table: "perfiles_docente",
                column: "docente_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "areas_especializacion",
                schema: "configuracion");

            migrationBuilder.DropTable(
                name: "clasificaciones_informe",
                schema: "prerrevision");

            migrationBuilder.DropTable(
                name: "perfiles_docente",
                schema: "configuracion");
        }
    }
}
