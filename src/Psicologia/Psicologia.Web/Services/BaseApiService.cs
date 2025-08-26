using DTOs;
using System.Text.Json;

namespace Psicologia.Web.Services
{
    public class BaseApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _json = new()
        {
            PropertyNamingPolicy = null,
            PropertyNameCaseInsensitive = true
        };

        public BaseApiService(HttpClient http) => _http = http;

        // GET
        public async Task<T?> GetAsync<T>(string url)
            => await _http.GetFromJsonAsync<T>(url, _json);

        // POST -> Respuesta
        public async Task<Respuesta?> PostAsync<TBody>(string url, TBody body)
        {
            var res = await _http.PostAsJsonAsync(url, body, _json);
            var data = await res.Content.ReadFromJsonAsync<Respuesta>(_json);
            if (!res.IsSuccessStatusCode && data is null)
                return new Respuesta { Error = true, Mensaje = $"HTTP {(int)res.StatusCode}: {res.ReasonPhrase}" };
            return data;
        }

        // PUT -> Respuesta
        public async Task<Respuesta?> PutAsync<TBody>(string url, TBody body)
        {
            var res = await _http.PutAsJsonAsync(url, body, _json);
            var data = await res.Content.ReadFromJsonAsync<Respuesta>(_json);
            if (!res.IsSuccessStatusCode && data is null)
                return new Respuesta { Error = true, Mensaje = $"HTTP {(int)res.StatusCode}: {res.ReasonPhrase}" };
            return data;
        }

        // DELETE -> Respuesta
        public async Task<Respuesta?> DeleteAsync(string url)
        {
            var res = await _http.DeleteAsync(url);
            var data = await res.Content.ReadFromJsonAsync<Respuesta>(_json);
            if (!res.IsSuccessStatusCode && data is null)
                return new Respuesta { Error = true, Mensaje = $"HTTP {(int)res.StatusCode}: {res.ReasonPhrase}" };
            return data;
        }
    }
}
