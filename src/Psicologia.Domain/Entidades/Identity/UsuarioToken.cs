using Microsoft.AspNetCore.Identity;

namespace Psicologia.Domain.Entidades.Identity
{
    public class UsuarioToken : IdentityUserToken<int>
    {
        public int Id { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}
