using Microsoft.AspNetCore.Identity;
using Psicologia.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Psicologia.Domain.Entidades.Identity
{
    public class Rol : IdentityRole<int>, IEntidad<int>, IAuditable
    {
        public Rol()
        {
            ReclamosRol = new List<RolReclamo>();
            UsuariosRoles = new List<UsuarioRol>();
            Activo = true;
        }

        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        #region Relaciones
        public IEnumerable<RolReclamo> ReclamosRol { get; set; }
        public IEnumerable<UsuarioRol> UsuariosRoles { get; set; }
        #endregion Relaciones

        #region IAuditable
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        #endregion IAuditable
    }
}
