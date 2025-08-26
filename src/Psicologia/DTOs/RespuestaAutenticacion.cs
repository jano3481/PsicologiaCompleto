namespace Psicologia.DTOs
{
    public class RespuestaAutenticacion
    {
        public string Token { get; set; }
        public DateTime Expiracion { get; set; }
        public string Mensaje { get; set; }
        public bool Error { get; set; }
    }
}
