using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record IniciarSesionPeticion(string Codigo, string Contrasena);

public record IniciarSesionRespuesta(string Token, DateTime ExpiraUtc, string Nombres, Rol Rol);

public record SolicitarRecuperacionPeticion(string Codigo);

public record ConfirmarRecuperacionPeticion(string Token, string NuevaContrasena);
