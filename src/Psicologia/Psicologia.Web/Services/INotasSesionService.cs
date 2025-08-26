using DTOs;

namespace Psicologia.Web.Services
{
    public interface INotasSesionService
    {
        Task<object> Get(int idNota);
        Task<Respuesta> Update(int idNota, object body);

        // IA
        Task<Respuesta> SugerirIntervenciones(int idNota);
        Task<Respuesta> SugerirHipotesisDx(int idNota);

        Task<Respuesta> AprobarSugerencia(int idSugerencia, int aprobadoPorUsuarioId);
    }

    public class NotasSesionService : INotasSesionService
    {
        private readonly BaseApiService _api;
        public NotasSesionService(BaseApiService api) => _api = api;

        public Task<object> Get(int idNota) => _api.GetAsync<object>($"api/notassesion/{idNota}");
        public Task<Respuesta> Update(int idNota, object body) => _api.PutAsync($"api/notassesion/{idNota}", body);

        public Task<Respuesta> SugerirIntervenciones(int idNota) => _api.PostAsync($"api/notassesion/{idNota}/ia/intervenciones", new { });
        public Task<Respuesta> SugerirHipotesisDx(int idNota) => _api.PostAsync($"api/notassesion/{idNota}/ia/hipotesis-dx", new { });

        public Task<Respuesta> AprobarSugerencia(int idSugerencia, int aprobadoPorUsuarioId)
            => _api.PutAsync($"api/notassesion/sugerencias/{idSugerencia}/aprobar?aprobadoPorUsuarioId={aprobadoPorUsuarioId}", new { });
    }
}
