using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class PracticantesYPadronUniversidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Las cuentas de estudiantes pasan a identidad.practicantes y los datos academicos al padron de la universidad
            // (cambio #37). Las cuentas anteriores no se migran: sus codigos de verificacion quedarian huerfanos.
            migrationBuilder.Sql("DELETE FROM identidad.codigos_verificacion;");

            migrationBuilder.DropForeignKey(
                name: "FK_codigos_verificacion_estudiantes_estudiante_id",
                schema: "identidad",
                table: "codigos_verificacion");

            migrationBuilder.DropTable(
                name: "estudiantes",
                schema: "identidad");

            migrationBuilder.DropIndex(
                name: "IX_secretarias_correo",
                schema: "identidad",
                table: "secretarias");

            migrationBuilder.DropIndex(
                name: "IX_docentes_correo",
                schema: "identidad",
                table: "docentes");

            migrationBuilder.RenameColumn(
                name: "estudiante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                newName: "practicante_id");

            migrationBuilder.RenameIndex(
                name: "IX_codigos_verificacion_estudiante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                newName: "IX_codigos_verificacion_practicante_id");

            migrationBuilder.CreateTable(
                name: "practicantes",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_estudiante = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: true),
                    ciclo_al_registrarse = table.Column<int>(type: "integer", nullable: false),
                    creditos_al_registrarse = table.Column<int>(type: "integer", nullable: false),
                    fecha_registro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado_cuenta = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_practicantes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_practicantes_codigo_estudiante",
                schema: "identidad",
                table: "practicantes",
                column: "codigo_estudiante",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_codigos_verificacion_practicantes_practicante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                column: "practicante_id",
                principalSchema: "identidad",
                principalTable: "practicantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_codigos_verificacion_practicantes_practicante_id",
                schema: "identidad",
                table: "codigos_verificacion");

            migrationBuilder.DropTable(
                name: "practicantes",
                schema: "identidad");

            migrationBuilder.RenameColumn(
                name: "practicante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                newName: "estudiante_id");

            migrationBuilder.RenameIndex(
                name: "IX_codigos_verificacion_practicante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                newName: "IX_codigos_verificacion_estudiante_id");

            migrationBuilder.CreateTable(
                name: "estudiantes",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    carrera = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ciclo_actual = table.Column<int>(type: "integer", nullable: false),
                    codigo_estudiante = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    creditos_aprobados = table.Column<int>(type: "integer", nullable: false),
                    estado_cuenta = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: true),
                    nombres = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estudiantes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_secretarias_correo",
                schema: "identidad",
                table: "secretarias",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_docentes_correo",
                schema: "identidad",
                table: "docentes",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_estudiantes_codigo_estudiante",
                schema: "identidad",
                table: "estudiantes",
                column: "codigo_estudiante",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_estudiantes_correo",
                schema: "identidad",
                table: "estudiantes",
                column: "correo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_codigos_verificacion_estudiantes_estudiante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                column: "estudiante_id",
                principalSchema: "identidad",
                principalTable: "estudiantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
