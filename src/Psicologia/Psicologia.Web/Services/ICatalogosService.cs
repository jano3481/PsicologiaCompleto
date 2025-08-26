namespace Psicologia.Web.Services
{
    public interface ICatalogosService
    {
        Task<IEnumerable<object>> Sexo();
        Task<IEnumerable<object>> Estado();
        Task<IEnumerable<object>> EstadoCita();
        Task<IEnumerable<object>> ModoAtencion();
        Task<IEnumerable<object>> EstadoPago();
        Task<IEnumerable<object>> MetodoPago();
        Task<IEnumerable<object>> ProveedorVideo();
        Task<IEnumerable<object>> EstadoVideoconsulta();
        Task<IEnumerable<object>> CanalNotificacion();
        Task<IEnumerable<object>> EstadoNotificacion();
        Task<IEnumerable<object>> TipoDiagnostico();
        Task<IEnumerable<object>> NivelRiesgo();
        Task<IEnumerable<object>> PermisoCompartido();
        Task<IEnumerable<object>> TipoSugerenciaIA();
    }

    public class CatalogosService : ICatalogosService
    {
        private readonly BaseApiService _api;
        public CatalogosService(BaseApiService api) => _api = api;

        public Task<IEnumerable<object>> Sexo() => _api.GetAsync<IEnumerable<object>>("api/catalogos/sexo")!;
        public Task<IEnumerable<object>> Estado() => _api.GetAsync<IEnumerable<object>>("api/catalogos/estado")!;
        public Task<IEnumerable<object>> EstadoCita() => _api.GetAsync<IEnumerable<object>>("api/catalogos/estado-cita")!;
        public Task<IEnumerable<object>> ModoAtencion() => _api.GetAsync<IEnumerable<object>>("api/catalogos/modo-atencion")!;
        public Task<IEnumerable<object>> EstadoPago() => _api.GetAsync<IEnumerable<object>>("api/catalogos/estado-pago")!;
        public Task<IEnumerable<object>> MetodoPago() => _api.GetAsync<IEnumerable<object>>("api/catalogos/metodo-pago")!;
        public Task<IEnumerable<object>> ProveedorVideo() => _api.GetAsync<IEnumerable<object>>("api/catalogos/proveedor-video")!;
        public Task<IEnumerable<object>> EstadoVideoconsulta() => _api.GetAsync<IEnumerable<object>>("api/catalogos/estado-videoconsulta")!;
        public Task<IEnumerable<object>> CanalNotificacion() => _api.GetAsync<IEnumerable<object>>("api/catalogos/canal-notificacion")!;
        public Task<IEnumerable<object>> EstadoNotificacion() => _api.GetAsync<IEnumerable<object>>("api/catalogos/estado-notificacion")!;
        public Task<IEnumerable<object>> TipoDiagnostico() => _api.GetAsync<IEnumerable<object>>("api/catalogos/tipo-diagnostico")!;
        public Task<IEnumerable<object>> NivelRiesgo() => _api.GetAsync<IEnumerable<object>>("api/catalogos/nivel-riesgo")!;
        public Task<IEnumerable<object>> PermisoCompartido() => _api.GetAsync<IEnumerable<object>>("api/catalogos/permiso-compartido")!;
        public Task<IEnumerable<object>> TipoSugerenciaIA() => _api.GetAsync<IEnumerable<object>>("api/catalogos/tipo-sugerencia-ia")!;
    }
}
