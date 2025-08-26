using DTOs;

namespace Psicologia.Web.Services
{
    public interface IPacientesService
    {
        Task<IEnumerable<object>> GetAll(int? idProfesional, string? q, int page, int size);
        Task<object?> GetById(int id);
        Task<IEnumerable<object>> Combo(int? idProfesional);
        Task<Respuesta> Create(object body);
        Task<Respuesta> Update(int id, object body);
        Task<Respuesta> Delete(int id);

        // Ficha
        Task<object> FichaByPaciente(int idPaciente);
        Task<Respuesta> FichaUpdate(int idFicha, object body);

        // Dx
        Task<IEnumerable<object>> DxByFicha(int idFicha);
        Task<Respuesta> DxCreate(object body);
        Task<Respuesta> DxUpdate(int idDx, object body);
        Task<Respuesta> DxDelete(int idDx);
    }

    public class PacientesService : IPacientesService
    {
        private readonly BaseApiService _api;
        public PacientesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> GetAll(int? idProfesional, string? q, int page, int size)
            => _api.GetAsync<IEnumerable<object>>($"api/pacientes?idProfesional={idProfesional}&q={Uri.EscapeDataString(q ?? "")}&page={page}&size={size}")!;
        public Task<object> GetById(int id) => _api.GetAsync<object>($"api/pacientes/{id}");
        public Task<IEnumerable<object>> Combo(int? idProfesional) => _api.GetAsync<IEnumerable<object>>($"api/pacientes/combo?idProfesional={idProfesional}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/pacientes", body);
        public Task<Respuesta> Update(int id, object body) => _api.PutAsync($"api/pacientes/{id}", body);
        public Task<Respuesta> Delete(int id) => _api.DeleteAsync($"api/pacientes/{id}");

        public Task<object> FichaByPaciente(int idPaciente) => _api.GetAsync<object>($"api/fichaspaciente/by-paciente/{idPaciente}");
        public Task<Respuesta> FichaUpdate(int idFicha, object body) => _api.PutAsync($"api/fichaspaciente/{idFicha}", body);

        public Task<IEnumerable<object>> DxByFicha(int idFicha) => _api.GetAsync<IEnumerable<object>>($"api/diagnosticosclinicos/by-ficha/{idFicha}")!;
        public Task<Respuesta> DxCreate(object body) => _api.PostAsync("api/diagnosticosclinicos", body);
        public Task<Respuesta> DxUpdate(int idDx, object body) => _api.PutAsync($"api/diagnosticosclinicos/{idDx}", body);
        public Task<Respuesta> DxDelete(int idDx) => _api.DeleteAsync($"api/diagnosticosclinicos/{idDx}");
    }
}
