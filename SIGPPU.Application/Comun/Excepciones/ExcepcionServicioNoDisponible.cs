namespace SIGPPU.Application.Comun.Excepciones;

public class ExcepcionServicioNoDisponible(string mensaje, Exception? causa = null) : Exception(mensaje, causa);
