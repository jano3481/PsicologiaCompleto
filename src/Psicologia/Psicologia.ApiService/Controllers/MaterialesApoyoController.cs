using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Psicologia.ApiService.Data;
using Psicologia.ApiService.Utilidades;
using Psicologia.Domain.Entidades.Negocio;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaterialesApoyoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MaterialesApoyoController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaterialApoyo>>> Get([FromQuery] int? idProfesional, [FromQuery] string q)
        {
            var query = _db.MaterialesApoyo.AsNoTracking().AsQueryable();
            if (idProfesional.HasValue) query = query.Where(x => x.IdProfesional == idProfesional);
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Titulo.Contains(q) || (x.Descripcion ?? "").Contains(q));
            return Ok(await query.OrderBy(x => x.Titulo).ToListAsync());
        }

        public record MaterialCreateDto(int IdProfesional, string Titulo, string UrlRecurso, string Descripcion, string TipoRecurso, string Etiquetas, bool EsPlantilla);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] MaterialCreateDto dto)
        {
            try
            {
                var m = new MaterialApoyo
                {
                    IdProfesional = dto.IdProfesional,
                    Titulo = dto.Titulo,
                    UrlRecurso = dto.UrlRecurso,
                    Descripcion = dto.Descripcion ?? "",
                    TipoRecurso = dto.TipoRecurso ?? "",
                    Etiquetas = dto.Etiquetas ?? "",
                    EsPlantilla = dto.EsPlantilla,
                    Estado = Psicologia.Domain.Tipos.Estado.Activo,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.MaterialesApoyo.Add(m);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Material creado", m, m.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear material", new[] { ex.Message }); }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AsignacionesMaterialController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AsignacionesMaterialController(AppDbContext db) => _db = db;

        public record AsignacionCreateDto(int IdPaciente, int MaterialApoyoId, string Instrucciones, DateTime? FechaVencimiento);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] AsignacionCreateDto dto)
        {
            try
            {
                if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.IdPaciente))
                    return RespuestaFactory.Fail("Paciente no existe");
                if (!await _db.MaterialesApoyo.AnyAsync(x => x.Id == dto.MaterialApoyoId))
                    return RespuestaFactory.Fail("Material no existe");
                if (await _db.AsignacionesMaterial.AnyAsync(x => x.IdPaciente == dto.IdPaciente && x.MaterialApoyoId == dto.MaterialApoyoId))
                    return RespuestaFactory.Fail("El material ya está asignado a este paciente.");

                var a = new AsignacionMaterial
                {
                    IdPaciente = dto.IdPaciente,
                    MaterialApoyoId = dto.MaterialApoyoId,
                    Instrucciones = dto.Instrucciones ?? "",
                    FechaVencimiento = dto.FechaVencimiento,
                    FechaAsignacion = DateTime.UtcNow,
                    Completado = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.AsignacionesMaterial.Add(a);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Material asignado", a, a.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al asignar material", new[] { ex.Message }); }
        }

        [HttpPut("{id:int}/completar")]
        public async Task<ActionResult<Respuesta>> Completar(int id)
        {
            try
            {
                var a = await _db.AsignacionesMaterial.FirstOrDefaultAsync(x => x.Id == id);
                if (a is null) return RespuestaFactory.Fail("Asignación no encontrada");
                a.Completado = true;
                a.FechaCompletado = DateTime.UtcNow;
                a.FechaModificacion = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Asignación completada", a, a.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al completar asignación", new[] { ex.Message }); }
        }

        [HttpGet("by-paciente/{idPaciente:int}")]
        public async Task<ActionResult<IEnumerable<AsignacionMaterial>>> ByPaciente(int idPaciente)
            => Ok(await _db.AsignacionesMaterial.AsNoTracking().Include(x => x.Material).Where(x => x.IdPaciente == idPaciente).ToListAsync());
    }

    [ApiController]
    [Route("api/[controller]")]
    public class TareasPacienteController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TareasPacienteController(AppDbContext db) => _db = db;

        [HttpGet("by-paciente/{idPaciente:int}")]
        public async Task<ActionResult<IEnumerable<TareaPaciente>>> ByPaciente(int idPaciente)
            => Ok(await _db.TareasPaciente.AsNoTracking().Where(x => x.IdPaciente == idPaciente).OrderByDescending(x => x.FechaAsignacion).ToListAsync());

        public record TareaCreateDto(int IdPaciente, int? IdSesion, string Titulo, string Descripcion, DateTime? FechaEntregaDeseada);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] TareaCreateDto dto)
        {
            try
            {
                if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.IdPaciente))
                    return RespuestaFactory.Fail("Paciente no existe");

                var t = new TareaPaciente
                {
                    IdPaciente = dto.IdPaciente,
                    IdSesion = dto.IdSesion,
                    Titulo = dto.Titulo,
                    Descripcion = dto.Descripcion ?? "",
                    FechaAsignacion = DateTime.UtcNow,
                    FechaEntregaDeseada = dto.FechaEntregaDeseada,
                    Completada = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.TareasPaciente.Add(t);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Tarea creada", t, t.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear tarea", new[] { ex.Message }); }
        }

        public record TareaEntregaDto(string RespuestaTexto, string RespuestaArchivoUrl, bool? Completada);
        [HttpPut("{id:int}/entregar")]
        public async Task<ActionResult<Respuesta>> Entregar(int id, [FromBody] TareaEntregaDto dto)
        {
            try
            {
                var t = await _db.TareasPaciente.FirstOrDefaultAsync(x => x.Id == id);
                if (t is null) return RespuestaFactory.Fail("Tarea no encontrada");

                t.RespuestaTexto = dto.RespuestaTexto ?? t.RespuestaTexto;
                t.RespuestaArchivoUrl = dto.RespuestaArchivoUrl ?? t.RespuestaArchivoUrl;
                if (dto.Completada.HasValue && dto.Completada.Value)
                {
                    t.Completada = true;
                    t.FechaCompletada = DateTime.UtcNow;
                }
                t.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Entrega registrada", t, t.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al registrar entrega", new[] { ex.Message }); }
        }
    }
}
