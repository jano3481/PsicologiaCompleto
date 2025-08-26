using DTOs;

namespace Psicologia.Web.Services
{
    public interface IIAService
    {
        Task<object> ResumenHistoria(int idPaciente);
        Task<object> PatronesEvolucion(int idPaciente);
        Task<Respuesta> SugerirTests(string sintomas);
        Task<Respuesta> DetectarRiesgo(string texto);
        Task<Respuesta> DetectarYCrearAlerta(int idSesion, string texto, bool crearAlerta = true);
    }

    public class IAService : IIAService
    {
        private readonly BaseApiService _api;
        public IAService(BaseApiService api) => _api = api;

        public Task<object> ResumenHistoria(int idPaciente) => _api.GetAsync<object>($"api/ia/pacientes/{idPaciente}/resumen-historia");
        public Task<object> PatronesEvolucion(int idPaciente) => _api.GetAsync<object>($"api/ia/pacientes/{idPaciente}/patrones-evolucion");
        public Task<Respuesta> SugerirTests(string sintomas) => _api.PostAsync("api/ia/tests/sugerir", new { Sintomas = sintomas });
        public Task<Respuesta> DetectarRiesgo(string texto) => _api.PostAsync("api/ia/riesgo/detectar", new { Texto = texto });
        public Task<Respuesta> DetectarYCrearAlerta(int idSesion, string texto, bool crearAlerta = true)
            => _api.PostAsync($"api/ia/sesiones/{idSesion}/riesgo/detectar-y-registrar", new { Texto = texto, CrearAlerta = crearAlerta });
    }
}
