namespace Psicologia.DTOs
{
    public class LoginResult
    {
        public bool Error { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expiracion { get; set; }
    }
}
