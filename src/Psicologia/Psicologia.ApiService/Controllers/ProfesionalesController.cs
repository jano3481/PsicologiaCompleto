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
    public class ProfesionalesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProfesionalesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Profesional>>> GetAll([FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int size = 50)
        {
            var query = _db.Profesionales.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.NombrePublico.Contains(q) || x.Especialidad.Contains(q));
            var data = await query.OrderBy(x => x.NombrePublico).Skip((page - 1) * size).Take(size).ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Profesional>> GetById(int id)
        {
            var item = await _db.Profesionales.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return item is null ? NotFound() : Ok(item);
        }

        public record ProfesionalCreateDto(int IdUsuario, string NombrePublico, string Especialidad, string RegistroProfesional, string Bio, string FotoUrl);

        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] ProfesionalCreateDto dto)
        {
            try
            {
                if (await _db.Profesionales.AnyAsync(x => x.IdUsuario == dto.IdUsuario))
                    return RespuestaFactory.Fail("Ya existe un profesional con ese IdUsuario.");

                var p = new Profesional
                {
                    IdUsuario = dto.IdUsuario,
                    NombrePublico = dto.NombrePublico,
                    Especialidad = dto.Especialidad,
                    RegistroProfesional = dto.RegistroProfesional ?? "",
                    Bio = dto.Bio ?? "",
                    FotoUrl = dto.FotoUrl ?? "",
                    Estado = Psicologia.Domain.Tipos.Estado.Activo,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Profesionales.Add(p);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Profesional creado", p, p.Id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al crear profesional", new[] { ex.Message });
            }
        }

        public record ProfesionalUpdateDto(string NombrePublico, string Especialidad, string RegistroProfesional, string Bio, string FotoUrl);

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta>> Update(int id, [FromBody] ProfesionalUpdateDto dto)
        {
            try
            {
                var p = await _db.Profesionales.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return RespuestaFactory.Fail("Profesional no encontrado");

                p.NombrePublico = dto.NombrePublico;
                p.Especialidad = dto.Especialidad;
                p.RegistroProfesional = dto.RegistroProfesional ?? "";
                p.Bio = dto.Bio ?? "";
                p.FotoUrl = dto.FotoUrl ?? "";
                p.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Profesional actualizado", p, p.Id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al actualizar profesional", new[] { ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var p = await _db.Profesionales.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return RespuestaFactory.Fail("Profesional no encontrado");

                // Si hay casos activos, bloquéalo o usa Restrict según reglas de negocio
                var tieneCasos = await _db.Pacientes.AnyAsync(x => x.IdProfesional == id);
                if (tieneCasos) return RespuestaFactory.Fail("No se puede eliminar: tiene pacientes asignados.");

                _db.Profesionales.Remove(p);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Profesional eliminado", id: id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al eliminar profesional", new[] { ex.Message });
            }
        }
    }
}
