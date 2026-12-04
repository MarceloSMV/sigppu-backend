using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun;

public class RelojSistema : IRelojSistema
{
    public DateTime UtcAhora => DateTime.UtcNow;
}
