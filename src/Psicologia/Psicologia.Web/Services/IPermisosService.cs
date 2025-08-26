using DTOs;

namespace Psicologia.Web.Services
{
    public interface IPermisosService
    {
        Task<IEnumerable<object>> ByPaciente(int idPaciente);
        Task<Respuesta> Conceder(object body);
        Task<Respuesta> Revocar(int idPermiso);
    }

    public interface ISupervisionesService
    {
        Task<IEnumerable<object>> Get(int? idSupervisor, int? idTerapeuta, int? idPaciente);
        Task<Respuesta> Create(object body);
    }

    public interface IAlertasRiesgoService
    {
        Task<IEnumerable<object>> BySesion(int idSesion);
        Task<Respuesta> Delete(int id);
    }

    public class PermisosService : IPermisosService
    {
        private readonly BaseApiService _api;
        public PermisosService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> ByPaciente(int idPaciente) => _api.GetAsync<IEnumerable<object>>($"api/permisoscompartidos/by-paciente/{idPaciente}")!;
        public Task<Respuesta> Conceder(object body) => _api.PostAsync("api/permisoscompartidos", body);
        public Task<Respuesta> Revocar(int idPermiso) => _api.PutAsync($"api/permisoscompartidos/{idPermiso}/revocar", new { });
    }

    public class SupervisionesService : ISupervisionesService
    {
        private readonly BaseApiService _api;
        public SupervisionesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Get(int? idSupervisor, int? idTerapeuta, int? idPaciente)
            => _api.GetAsync<IEnumerable<object>>($"api/supervisiones?idSupervisor={idSupervisor}&idTerapeuta={idTerapeuta}&idPaciente={idPaciente}")!;
        public Task<Respuesta> Create(object body) => _api.PostAsync("api/supervisiones", body);
    }

    public class AlertasRiesgoService : IAlertasRiesgoService
    {
        private readonly BaseApiService _api;
        public AlertasRiesgoService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> BySesion(int idSesion) => _api.GetAsync<IEnumerable<object>>($"api/alertasriesgo/by-sesion/{idSesion}")!;
        public Task<Respuesta> Delete(int id) => _api.DeleteAsync($"api/alertasriesgo/{id}");
    }
}
