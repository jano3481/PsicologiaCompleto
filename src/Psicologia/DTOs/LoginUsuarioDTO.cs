using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Psicologia.DTOs
{
    public class LoginUsuarioDTO
    {
        [Required]
        [StringLength(100, ErrorMessage = "El {0} debe tener al menos {2} caracteres de longitud.", MinimumLength = 4)]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Clave { get; set; }

        [DisplayName("Recordar usuario")]
        public bool RememberMe { get; set; }
    }
}
