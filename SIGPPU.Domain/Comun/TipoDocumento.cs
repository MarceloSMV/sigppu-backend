namespace SIGPPU.Domain.Comun;

// Documentos PDF que acompanan al informe de practicas (.docx) en el expediente (cambio #54).
public enum TipoDocumento
{
    // Solicitud simple dirigida a la Escuela.
    SolicitudSimple,

    // Fotocopia de la constancia de trabajo legalizada: con ella la Secretaria verifica RN-02 (D-27).
    ConstanciaLegalizada,

    // Fotocopia del DNI.
    CopiaDni,

    // Voucher del pago del tributo 08967 (Banco de la Nacion o caja de la UNTELS).
    VoucherPago,
}
