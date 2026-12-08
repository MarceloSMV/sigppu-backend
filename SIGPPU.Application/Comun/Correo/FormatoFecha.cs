namespace SIGPPU.Application.Comun.Correo;

// Fechas de los correos en hora de Lima (las de la BD estan en UTC). El Peru no aplica horario de verano: UTC-5 fijo.
// Los nombres van escritos aqui para no depender de la cultura instalada en el servidor.
public static class FormatoFecha
{
    private static readonly string[] Meses =
        ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

    private static readonly string[] Dias = ["domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado"];

    public static DateTime ALima(DateTime fecha) =>
        fecha.Kind == DateTimeKind.Local ? fecha : fecha.AddHours(-5);

    // 07/12/2026
    public static string Corta(DateTime fecha) => ALima(fecha).ToString(@"dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

    // lunes 14 de diciembre de 2026
    public static string Larga(DateTime fecha)
    {
        var lima = ALima(fecha);
        return $"{Dias[(int)lima.DayOfWeek]} {lima.Day} de {Meses[lima.Month - 1]} de {lima.Year}";
    }
}
