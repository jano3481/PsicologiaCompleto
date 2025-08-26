using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Psicologia.Domain.Tipos;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogosController : ControllerBase
    {
        [HttpGet("sexo")]
        public ActionResult<IEnumerable<object>> Sexo()
            => Ok(Enum.GetValues(typeof(Sexo)).Cast<Sexo>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("estado-cita")]
        public ActionResult<IEnumerable<object>> EstadoCita()
            => Ok(Enum.GetValues(typeof(EstadoCita)).Cast<EstadoCita>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("estado")]
        public ActionResult<IEnumerable<object>> Estado()
            => Ok(Enum.GetValues(typeof(Estado)).Cast<Estado>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("modo-atencion")]
        public ActionResult<IEnumerable<object>> ModoAtencion()
            => Ok(Enum.GetValues(typeof(ModoAtencion)).Cast<ModoAtencion>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("estado-pago")]
        public ActionResult<IEnumerable<object>> EstadoPago()
            => Ok(Enum.GetValues(typeof(EstadoPago)).Cast<EstadoPago>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("metodo-pago")]
        public ActionResult<IEnumerable<object>> MetodoPago()
            => Ok(Enum.GetValues(typeof(MetodoPago)).Cast<MetodoPago>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("proveedor-video")]
        public ActionResult<IEnumerable<object>> ProveedorVideo()
            => Ok(Enum.GetValues(typeof(ProveedorVideo)).Cast<ProveedorVideo>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("estado-videoconsulta")]
        public ActionResult<IEnumerable<object>> EstadoVideoconsulta()
            => Ok(Enum.GetValues(typeof(EstadoVideoconsulta)).Cast<EstadoVideoconsulta>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("canal-notificacion")]
        public ActionResult<IEnumerable<object>> CanalNotificacion()
            => Ok(Enum.GetValues(typeof(CanalNotificacion)).Cast<CanalNotificacion>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("estado-notificacion")]
        public ActionResult<IEnumerable<object>> EstadoNotificacion()
            => Ok(Enum.GetValues(typeof(EstadoNotificacion)).Cast<EstadoNotificacion>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("tipo-diagnostico")]
        public ActionResult<IEnumerable<object>> TipoDiagnostico()
            => Ok(Enum.GetValues(typeof(TipoDiagnostico)).Cast<TipoDiagnostico>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("nivel-riesgo")]
        public ActionResult<IEnumerable<object>> NivelRiesgo()
            => Ok(Enum.GetValues(typeof(NivelRiesgo)).Cast<NivelRiesgo>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("permiso-compartido")]
        public ActionResult<IEnumerable<object>> PermisoCompartido()
            => Ok(Enum.GetValues(typeof(PermisoCompartido)).Cast<PermisoCompartido>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));

        [HttpGet("tipo-sugerencia-ia")]
        public ActionResult<IEnumerable<object>> TipoSugerenciaIA()
            => Ok(Enum.GetValues(typeof(TipoSugerenciaIA)).Cast<TipoSugerenciaIA>().Select(e => new { Id = (int)e, Nombre = e.ToString() }));
    }
}
