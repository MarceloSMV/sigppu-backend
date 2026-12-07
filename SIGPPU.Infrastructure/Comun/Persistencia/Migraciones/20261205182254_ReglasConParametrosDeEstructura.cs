using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ReglasConParametrosDeEstructura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Los subtitulos obligatorios y el orden de secciones pasan del codigo a los parametros de cada regla.
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""seccion"":""Indices"",""nombre"":""Indices"",""subtitulos"":[""indice"",""indice de tablas"",""indice de figuras""]}' WHERE codigo = 'PR-07';");
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""seccion"":""Introduccion"",""nombre"":""Introduccion"",""subtitulos"":[""introduccion""]}' WHERE codigo = 'PR-08';");
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""seccion"":""CapituloI"",""nombre"":""Capitulo I"",""subtitulos"":[""capitulo i"",""1.1"",""1.2"",""1.3"",""1.4"",""1.5""]}' WHERE codigo = 'PR-09';");
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""seccion"":""CapituloII"",""nombre"":""Capitulo II"",""subtitulos"":[""capitulo ii"",""2.1"",""2.1.1"",""2.1.2"",""2.1.3"",""2.1.4"",""2.1.5""]}' WHERE codigo = 'PR-10';");
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""seccion"":""ConclusionesRecomendacionesReferenciasEvidenciasAnexos"",""nombre"":""Secciones finales"",""subtitulos"":[""conclusiones"",""recomendaciones"",""referencias"",""evidencias"",""anexos""]}' WHERE codigo = 'PR-11';");
            migrationBuilder.Sql(@"UPDATE configuracion.reglas_prerrevision SET parametros_json = '{""orden"":[""indice"",""introduccion"",""capitulo i"",""capitulo ii"",""conclusiones"",""recomendaciones"",""referencias"",""evidencias"",""anexos""]}' WHERE codigo = 'PR-12';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
