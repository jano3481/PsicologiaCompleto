using DTOs;

namespace Psicologia.Web.Services
{
    public interface INotificacionesService
    {
        Task<IEnumerable<object>> Get(int? estado, DateTime? hasta);
        Task<Respuesta?> Create(object body);
        Task<Respuesta?> MarcarEnviada(int id);
    }

    public interface IPagosService
    {
        Task<IEnumerable<object>> ByCita(int idCita);
        Task<Respuesta?> Registrar(object body);
    }

    public class NotificacionesService : INotificacionesService
    {
        private readonly BaseApiService _api;
        public NotificacionesService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Get(int? estado, DateTime? hasta)
            => _api.GetAsync<IEnumerable<object>>($"api/notificaciones?estado={estado}&hasta={(hasta?.ToString("o"))}")!;
        public Task<Respuesta?> Create(object body) => _api.PostAsync("api/notificaciones", body);
        public Task<Respuesta?> MarcarEnviada(int id) => _api.PutAsync($"api/notificaciones/{id}/marcar-enviada", new { });
    }

    public class PagosService : IPagosService
    {
        private readonly BaseApiService _api;
        public PagosService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> ByCita(int idCita) => _api.GetAsync<IEnumerable<object>>($"api/pagos/by-cita/{idCita}")!;
        public Task<Respuesta?> Registrar(object body) => _api.PostAsync("api/pagos", body);
    }
}
