using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class QuitarPeriodoPractica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "horas_diarias_maximas",
                schema: "configuracion",
                table: "parametros_tramite");

            migrationBuilder.DropColumn(
                name: "practica_fin",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "practica_horas_diarias",
                schema: "tramite",
                table: "expedientes");

            migrationBuilder.DropColumn(
                name: "practica_inicio",
                schema: "tramite",
                table: "expedientes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "horas_diarias_maximas",
                schema: "configuracion",
                table: "parametros_tramite",
                type: "integer",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.AddColumn<DateOnly>(
                name: "practica_fin",
                schema: "tramite",
                table: "expedientes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "practica_horas_diarias",
                schema: "tramite",
                table: "expedientes",
                type: "integer",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.AddColumn<DateOnly>(
                name: "practica_inicio",
                schema: "tramite",
                table: "expedientes",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }
    }
}
