using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Psicologia.Domain.Interfaces
{
    public interface IAuditable
    {
        int? UsuarioCreacion { get; set; }
        int? UsuarioModificacion { get; set; }
        DateTime FechaCreacion { get; set; }
        DateTime? FechaModificacion { get; set; }
    }

    
}
