namespace Psicologia.DTOs
{
    public class RegistroUsuarioDTO
    {
        public int? Id { get; set; }
        public int IdRol { get; set; }
        public string Identificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string Direccion { get; set; }
        public string TelefonoMovil { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public int? UsuarioCreacion { get; set; }
        public string PasswordHash { get; set; }
    }
}
