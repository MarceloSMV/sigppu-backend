using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class SepararEstudianteDocenteSecretaria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usuarios",
                schema: "identidad");

            migrationBuilder.AddColumn<int>(
                name: "ciclo_minimo",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "creditos_minimos",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "docentes",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_docente = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: false),
                    nombres = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docentes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "estudiantes",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_estudiante = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: true),
                    nombres = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    carrera = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ciclo_actual = table.Column<int>(type: "integer", nullable: false),
                    creditos_aprobados = table.Column<int>(type: "integer", nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estado_cuenta = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estudiantes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "secretarias",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: false),
                    nombres = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_secretarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tokens_confirmacion_acceso",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    estudiante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "text", nullable: false),
                    usado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tokens_confirmacion_acceso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tokens_desbloqueo_cuenta",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    estudiante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "text", nullable: false),
                    usado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tokens_desbloqueo_cuenta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "codigos_verificacion",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_hash = table.Column<string>(type: "text", nullable: false),
                    expira = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    intentos_fallidos = table.Column<int>(type: "integer", nullable: false),
                    generacion = table.Column<int>(type: "integer", nullable: false),
                    vigente = table.Column<bool>(type: "boolean", nullable: false),
                    estudiante_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_codigos_verificacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_codigos_verificacion_estudiantes_estudiante_id",
                        column: x => x.estudiante_id,
                        principalSchema: "identidad",
                        principalTable: "estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_codigos_verificacion_estudiante_id",
                schema: "identidad",
                table: "codigos_verificacion",
                column: "estudiante_id");

            migrationBuilder.CreateIndex(
                name: "IX_docentes_codigo_docente",
                schema: "identidad",
                table: "docentes",
                column: "codigo_docente",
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

            migrationBuilder.CreateIndex(
                name: "IX_secretarias_correo",
                schema: "identidad",
                table: "secretarias",
                column: "correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "codigos_verificacion",
                schema: "identidad");

            migrationBuilder.DropTable(
                name: "docentes",
                schema: "identidad");

            migrationBuilder.DropTable(
                name: "secretarias",
                schema: "identidad");

            migrationBuilder.DropTable(
                name: "tokens_confirmacion_acceso",
                schema: "identidad");

            migrationBuilder.DropTable(
                name: "tokens_desbloqueo_cuenta",
                schema: "identidad");

            migrationBuilder.DropTable(
                name: "estudiantes",
                schema: "identidad");

            migrationBuilder.DropColumn(
                name: "ciclo_minimo",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "creditos_minimos",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.CreateTable(
                name: "usuarios",
                schema: "identidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    codigo_estudiante = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    escuela = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_contrasena = table.Column<string>(type: "text", nullable: false),
                    nombres = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_correo",
                schema: "identidad",
                table: "usuarios",
                column: "correo",
                unique: true);
        }
    }
}
