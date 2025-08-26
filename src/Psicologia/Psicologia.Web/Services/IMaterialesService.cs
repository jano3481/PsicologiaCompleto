using DTOs;

namespace Psicologia.Web.Services
{
    public interface IMaterialesService
    {
        Task<IEnumerable<object>> Get(int? idProfesional, string? q);
        Task<Respuesta> Create(object body);
    }

    public interface IAsignacionesMaterialService
    {
        Task<IEnumerable<object>> ByPaciente(int idPaciente);
        Task<Respuesta> Create(object body);
        Task<Respuesta> Completar(int id);
    }

    public interface ITareasPacienteService
    {
        Task<IEnumerable<object>> ByPaciente(int idPaciente);
        Task<Respuesta> Create(object body);
        Task<Respuesta> Entregar(int id, object body);
    }

    public class MaterialesService : IMaterialesService
    {
        private readonly BaseApiService _api;
        public MaterialesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Get(int? idProfesional, string? q)
            => _api.GetAsync<IEnumerable<object>>($"api/materialesapoyo?idProfesional={idProfesional}&q={Uri.EscapeDataString(q ?? "")}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/materialesapoyo", body);
    }

    public class AsignacionesMaterialService : IAsignacionesMaterialService
    {
        private readonly BaseApiService _api;
        public AsignacionesMaterialService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> ByPaciente(int idPaciente) => _api.GetAsync<IEnumerable<object>>($"api/asignacionesmaterial/by-paciente/{idPaciente}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/asignacionesmaterial", body);
        public Task<Respuesta> Completar(int id) => _api.PutAsync($"api/asignacionesmaterial/{id}/completar", new { });
    }

    public class TareasPacienteService : ITareasPacienteService
    {
        private readonly BaseApiService _api;
        public TareasPacienteService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> ByPaciente(int idPaciente) => _api.GetAsync<IEnumerable<object>>($"api/tareaspaciente/by-paciente/{idPaciente}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/tareaspaciente", body);
        public Task<Respuesta> Entregar(int id, object body) => _api.PutAsync($"api/tareaspaciente/{id}/entregar", body);
    }
}
