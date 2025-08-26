namespace Psicologia.Web.Services
{
    public interface IDashboardsService
    {
        Task<object> ResumenProfesional(int idProfesional, DateTime? desde, DateTime? hasta);
        Task<object> PendientesPaciente(int idPaciente);
    }

    public class DashboardsService : IDashboardsService
    {
        private readonly BaseApiService _api;
        public DashboardsService(BaseApiService api) => _api = api;

        public Task<object> ResumenProfesional(int idProfesional, DateTime? desde, DateTime? hasta)
            => _api.GetAsync<object>($"api/dashboards/resumen-profesional/{idProfesional}?desde={(desde?.ToString("o"))}&hasta={(hasta?.ToString("o"))}");
        public Task<object> PendientesPaciente(int idPaciente)
            => _api.GetAsync<object>($"api/dashboards/pendientes-paciente/{idPaciente}");
    }
}
