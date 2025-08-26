using DTOs;

namespace Psicologia.Web.Services
{
    public interface IProfesionalesService
    {
        Task<IEnumerable<object>> GetAll(string? q = null, int page = 1, int size = 50);
        Task<object> GetById(int id);
        Task<Respuesta> Create(object body);
        Task<Respuesta> Update(int id, object body);
        Task<Respuesta> Delete(int id);
    }

    public class ProfesionalesService : IProfesionalesService
    {
        private readonly BaseApiService _api;
        public ProfesionalesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> GetAll(string? q = null, int page = 1, int size = 50)
            => _api.GetAsync<IEnumerable<object>>($"api/profesionales?q={Uri.EscapeDataString(q ?? "")}&page={page}&size={size}")!;
        public Task<object> GetById(int id) => _api.GetAsync<object>($"api/profesionales/{id}");
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/profesionales", body);
        public Task<Respuesta> Update(int id, object body) => _api.PutAsync($"api/profesionales/{id}", body);
        public Task<Respuesta> Delete(int id) => _api.DeleteAsync($"api/profesionales/{id}");
    }
}
