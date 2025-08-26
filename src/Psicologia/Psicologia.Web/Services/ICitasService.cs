using DTOs;

namespace Psicologia.Web.Services
{
    public interface ICitasService
    {
        Task<IEnumerable<object>> Get(int? idProfesional, int? idPaciente, DateTime? desde, DateTime? hasta);
        Task<Respuesta> Programar(object body);
        Task<Respuesta> CambiarEstado(int idCita, int estado);
        Task<Respuesta> Delete(int idCita);
    }

    public class CitasService : ICitasService
    {
        private readonly BaseApiService _api;
        public CitasService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Get(int? idProfesional, int? idPaciente, DateTime? desde, DateTime? hasta)
        {
            var qs = $"idProfesional={idProfesional}&idPaciente={idPaciente}&desde={(desde?.ToString("o"))}&hasta={(hasta?.ToString("o"))}";
            return _api.GetAsync<IEnumerable<object>>($"api/citas?{qs}")!;
        }
        public Task<Respuesta> Programar(object body) => _api.PostAsync("api/citas/programar", body);
        public Task<Respuesta> CambiarEstado(int idCita, int estado) => _api.PutAsync($"api/citas/{idCita}/estado?estado={estado}", new { });
        public Task<Respuesta> Delete(int idCita) => _api.DeleteAsync($"api/citas/{idCita}");
    }
}
