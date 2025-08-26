using DTOs;

namespace Psicologia.Web.Services
{
    public interface IAdjuntosService
    {
        Task<IEnumerable<object>> ByPaciente(int idPaciente);
        Task<Respuesta> Create(object body);
        Task<Respuesta> Delete(int id);
    }

    public class AdjuntosService : IAdjuntosService
    {
        private readonly BaseApiService _api;
        public AdjuntosService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> ByPaciente(int idPaciente) => _api.GetAsync<IEnumerable<object>>($"api/adjuntos/by-paciente/{idPaciente}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/adjuntos", body);
        public Task<Respuesta> Delete(int id) => _api.DeleteAsync($"api/adjuntos/{id}");
    }
}
