using Microsoft.AspNetCore.Identity;

namespace Psicologia.Domain.Entidades.Identity
{
    public class UsuarioRol : IdentityUserRole<int>
    {
        public int Id { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Rol Rol { get; set; }
    }
}
