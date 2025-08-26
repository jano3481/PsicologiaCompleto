using Microsoft.AspNetCore.Identity;

namespace Psicologia.Domain.Entidades.Identity
{
    public class UsuarioAcceso : IdentityUserLogin<int>
    {
        public int Id { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}
