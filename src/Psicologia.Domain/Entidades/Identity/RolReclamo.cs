using Microsoft.AspNetCore.Identity;

namespace Psicologia.Domain.Entidades.Identity
{
    public class RolReclamo : IdentityRoleClaim<int>
    {
        public virtual Rol Rol { get; set; }
    }
}
