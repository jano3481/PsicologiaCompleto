using Microsoft.AspNetCore.Identity;
using Psicologia.Domain.Interfaces;
using Psicologia.Domain.Tipos;

namespace Psicologia.Domain.Entidades.Identity
{
    public class Usuario : IdentityUser<int>, IAuditable, IEntidad<int>
    {
        public string Identificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string Direccion { get; set; }
        public string TelefonoMovil { get; set; }
        public Estado Estado { get; set; }

        #region IAuditable
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        #endregion
        #region Relaciones
        public IEnumerable<UsuarioReclamo> ReclamosUsuario { get; set; }
        public IEnumerable<UsuarioAcceso> AccesosUsuario { get; set; }
        public IEnumerable<UsuarioRol> UsuariosRoles { get; set; }
        public IEnumerable<UsuarioToken> TokensUsuario { get; set; }


        #endregion
    }
}
