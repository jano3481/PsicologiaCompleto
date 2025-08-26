using Psicologia.DTOs;

namespace Psicologia.Web.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http) => _http = http;

        // POST: /api/Identity/login
        public async Task<LoginResult> LoginAsync(LoginUsuarioDTO dto, CancellationToken ct = default)
        {
            var resp = await _http.PostAsJsonAsync("api/Identity/login", dto, ct);

            if (!resp.IsSuccessStatusCode)
            {
                return new LoginResult
                {
                    Error = true,
                    Mensaje = $"Error {(int)resp.StatusCode}: {resp.ReasonPhrase}"
                };
            }

            var data = await resp.Content.ReadFromJsonAsync<RespuestaAutenticacion>(cancellationToken: ct);
            if (data is null)
            {
                return new LoginResult { Error = true, Mensaje = "Respuesta vacía del servidor." };
            }

            return new LoginResult
            {
                Error = data.Error,
                Mensaje = data.Mensaje,
                Token = data.Token,
                Expiracion = data.Expiracion
            };
        }

        // POST: /api/Identity/registrar
        public async Task<LoginResult?> RegistrarAsync(RegistroUsuarioDTO dto, CancellationToken ct = default)
        {
            var resp = await _http.PostAsJsonAsync("api/Identity/registrar", dto, ct);

            if (!resp.IsSuccessStatusCode)
            {
                return new LoginResult
                {
                    Error = true,
                    Mensaje = $"Error {(int)resp.StatusCode}: {resp.ReasonPhrase}"
                };
            }

            var data = await resp.Content.ReadFromJsonAsync<RespuestaAutenticacion>(cancellationToken: ct);
            if (data is null)
            {
                return new LoginResult { Error = true, Mensaje = "Respuesta vacía del servidor." };
            }

            return new LoginResult
            {
                Error = data.Error,
                Mensaje = data.Mensaje,
                Token = data.Token,
                Expiracion = data.Expiracion
            };
        }
    }
}
