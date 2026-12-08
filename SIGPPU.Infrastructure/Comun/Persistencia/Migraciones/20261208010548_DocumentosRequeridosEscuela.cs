using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGPPU.Infrastructure.Comun.Persistencia.Migraciones
{
    /// <summary>
    /// Cambio #54: documentos que pide la Escuela. Solo datos (el tipo se guarda como texto, el modelo no cambia):
    /// CartaPresentacion -> SolicitudSimple, ConstanciaTrabajo -> ConstanciaLegalizada, ComprobantePago -> VoucherPago,
    /// y CopiaDni se agrega a los requisitos obligatorios en el orden de la Escuela.
    /// </summary>
    public partial class DocumentosRequeridosEscuela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE tramite.documentos_expediente SET tipo = CASE tipo
                    WHEN 'CartaPresentacion' THEN 'SolicitudSimple'
                    WHEN 'ConstanciaTrabajo' THEN 'ConstanciaLegalizada'
                    WHEN 'ComprobantePago' THEN 'VoucherPago'
                    ELSE tipo END;

                UPDATE configuracion.parametros_tramite p SET requisitos_obligatorios = array_to_string(array(
                    SELECT u.t
                    FROM unnest(ARRAY['SolicitudSimple', 'ConstanciaLegalizada', 'CopiaDni', 'VoucherPago']) WITH ORDINALITY u(t, o)
                    WHERE u.t = 'CopiaDni' OR u.t = ANY (string_to_array(
                        replace(replace(replace(coalesce(p.requisitos_obligatorios, ''),
                            'CartaPresentacion', 'SolicitudSimple'),
                            'ConstanciaTrabajo', 'ConstanciaLegalizada'),
                            'ComprobantePago', 'VoucherPago'), ','))
                    ORDER BY u.o), ',');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Las copias de DNI no existian antes: se quitan sus registros (el archivo queda en el almacenamiento).
            migrationBuilder.Sql("""
                DELETE FROM tramite.documentos_expediente WHERE tipo = 'CopiaDni';

                UPDATE tramite.documentos_expediente SET tipo = CASE tipo
                    WHEN 'SolicitudSimple' THEN 'CartaPresentacion'
                    WHEN 'ConstanciaLegalizada' THEN 'ConstanciaTrabajo'
                    WHEN 'VoucherPago' THEN 'ComprobantePago'
                    ELSE tipo END;

                UPDATE configuracion.parametros_tramite SET requisitos_obligatorios =
                    trim(both ',' from replace(replace(replace(replace(replace(requisitos_obligatorios,
                        'CopiaDni', ''), ',,', ','),
                        'SolicitudSimple', 'CartaPresentacion'),
                        'ConstanciaLegalizada', 'ConstanciaTrabajo'),
                        'VoucherPago', 'ComprobantePago'));
                """);
        }
    }
}
