using Microsoft.AspNetCore.Identity;

namespace Psicologia.Domain.Entidades.Identity
{
    public class UsuarioReclamo : IdentityUserClaim<int>
    {
        public virtual Usuario Usuario { get; set; }
    }
}
