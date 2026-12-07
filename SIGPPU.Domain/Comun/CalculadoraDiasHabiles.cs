namespace SIGPPU.Domain.Comun;

public static class CalculadoraDiasHabiles
{
    public static DateTime Sumar(DateTime fecha, int diasHabiles)
    {
        var resultado = fecha;
        var restantes = diasHabiles;
        while (restantes > 0)
        {
            resultado = resultado.AddDays(1);
            if (resultado.DayOfWeek != DayOfWeek.Saturday && resultado.DayOfWeek != DayOfWeek.Sunday)
            {
                restantes--;
            }
        }

        return resultado;
    }

}
