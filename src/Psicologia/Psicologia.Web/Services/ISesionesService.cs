using DTOs;

namespace Psicologia.Web.Services
{
    public interface ISesionesService
    {
        Task<IEnumerable<object>> Get(int? idPaciente, int? idProfesional, DateTime? desde, DateTime? hasta);
        Task<Respuesta> Create(object body);
        Task<Respuesta> CrearNota(int idSesion, object body);
        Task<Respuesta> CrearAlerta(int idSesion, object body);

        // IA
        Task<Respuesta> IaSoapDraft(int idSesion, object body);
    }

    public class SesionesService : ISesionesService
    {
        private readonly BaseApiService _api;
        public SesionesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Get(int? idPaciente, int? idProfesional, DateTime? desde, DateTime? hasta)
        {
            var qs = $"idPaciente={idPaciente}&idProfesional={idProfesional}&desde={(desde?.ToString("o"))}&hasta={(hasta?.ToString("o"))}";
            return _api.GetAsync<IEnumerable<object>>($"api/sesiones?{qs}")!;
        }

        public Task<Respuesta> Create(object body) => _api.PostAsync("api/sesiones", body);
        public Task<Respuesta> CrearNota(int idSesion, object body) => _api.PostAsync($"api/sesiones/{idSesion}/nota", body);
        public Task<Respuesta> CrearAlerta(int idSesion, object body) => _api.PostAsync($"api/sesiones/{idSesion}/alerta-riesgo", body);

        public Task<Respuesta> IaSoapDraft(int idSesion, object body) => _api.PostAsync($"api/sesiones/{idSesion}/ia/soap-draft", body);
    }
}
