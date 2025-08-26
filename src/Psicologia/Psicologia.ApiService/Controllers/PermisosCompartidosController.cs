using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Psicologia.ApiService.Data;
using Psicologia.ApiService.Utilidades;
using Psicologia.Domain.Entidades.Negocio;
using Psicologia.Domain.Tipos;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermisosCompartidosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PermisosCompartidosController(AppDbContext db) => _db = db;

        [HttpGet("by-paciente/{idPaciente:int}")]
        public async Task<ActionResult<IEnumerable<PermisoCompartidoRegistro>>> ByPaciente(int idPaciente)
            => Ok(await _db.PermisosCompartidos.AsNoTracking().Where(x => x.IdPaciente == idPaciente).ToListAsync());

        public record PermisoCreateDto(int IdPaciente, int IdProfesionalOwner, int IdProfesionalInvitado, int Permiso);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Conceder([FromBody] PermisoCreateDto dto)
        {
            try
            {
                if (await _db.PermisosCompartidos.AnyAsync(x => x.IdPaciente == dto.IdPaciente && x.IdProfesionalInvitado == dto.IdProfesionalInvitado))
                    return RespuestaFactory.Fail("Ya existe un permiso para ese profesional invitado en este paciente.");

                var p = new PermisoCompartidoRegistro
                {
                    IdPaciente = dto.IdPaciente,
                    IdProfesionalOwner = dto.IdProfesionalOwner,
                    IdProfesionalInvitado = dto.IdProfesionalInvitado,
                    Permiso = (PermisoCompartido)dto.Permiso,
                    FechaOtorgado = DateTime.UtcNow,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.PermisosCompartidos.Add(p);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Permiso concedido", p, p.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al conceder permiso", new[] { ex.Message }); }
        }

        [HttpPut("{id:int}/revocar")]
        public async Task<ActionResult<Respuesta>> Revocar(int id)
        {
            try
            {
                var p = await _db.PermisosCompartidos.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return RespuestaFactory.Fail("Permiso no encontrado");
                p.FechaRevocado = DateTime.UtcNow;
                p.FechaModificacion = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Permiso revocado", p, p.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al revocar permiso", new[] { ex.Message }); }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class SupervisionesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SupervisionesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupervisionCaso>>> Get([FromQuery] int? idSupervisor, [FromQuery] int? idTerapeuta, [FromQuery] int? idPaciente)
        {
            var q = _db.SupervisionesCaso.AsNoTracking().AsQueryable();
            if (idSupervisor.HasValue) q = q.Where(x => x.IdSupervisor == idSupervisor);
            if (idTerapeuta.HasValue) q = q.Where(x => x.IdTerapeuta == idTerapeuta);
            if (idPaciente.HasValue) q = q.Where(x => x.IdPaciente == idPaciente);
            return Ok(await q.OrderByDescending(x => x.Fecha).ToListAsync());
        }

        public record SupervisionCreateDto(int IdSupervisor, int IdTerapeuta, int? IdPaciente, int? IdSesion, string Comentarios);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] SupervisionCreateDto dto)
        {
            try
            {
                var s = new SupervisionCaso
                {
                    IdSupervisor = dto.IdSupervisor,
                    IdTerapeuta = dto.IdTerapeuta,
                    IdPaciente = dto.IdPaciente,
                    IdSesion = dto.IdSesion,
                    Comentarios = dto.Comentarios ?? "",
                    Fecha = DateTime.UtcNow,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.SupervisionesCaso.Add(s);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Supervisión registrada", s, s.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear supervisión", new[] { ex.Message }); }
        }
    }
}
