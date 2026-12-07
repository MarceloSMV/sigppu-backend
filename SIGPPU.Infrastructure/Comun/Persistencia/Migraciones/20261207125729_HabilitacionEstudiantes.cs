using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class HabilitacionEstudiantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_habilitacion",
                schema: "identidad",
                table: "practicantes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "habilitado_por_id",
                schema: "identidad",
                table: "practicantes",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fecha_habilitacion",
                schema: "identidad",
                table: "practicantes");

            migrationBuilder.DropColumn(
                name: "habilitado_por_id",
                schema: "identidad",
                table: "practicantes");
        }
    }
}
