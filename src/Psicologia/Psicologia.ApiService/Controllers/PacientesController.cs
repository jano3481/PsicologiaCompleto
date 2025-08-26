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
    public class PacientesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PacientesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll([FromQuery] int? idProfesional, [FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int size = 50)
        {
            var query = _db.Pacientes.AsNoTracking().AsQueryable();
            if (idProfesional.HasValue) query = query.Where(x => x.IdProfesional == idProfesional.Value);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Nombres.Contains(q) || x.Apellidos.Contains(q) || x.Documento.Contains(q) || (x.Email ?? "").Contains(q));

            var data = await query
                .OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres)
                .Skip((page - 1) * size).Take(size)
                .Select(x => new
                {
                    x.Id,
                    x.Nombres,
                    x.Apellidos,
                    x.Documento,
                    x.Email,
                    x.Telefono,
                    x.Sexo,
                    x.Estado,
                    x.IdProfesional
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetById(int id)
        {
            var item = await _db.Pacientes.AsNoTracking()
                .Include(x => x.Ficha)
                .FirstOrDefaultAsync(x => x.Id == id);

            return item is null ? NotFound() : Ok(item);
        }

        public record PacienteCreateDto(int IdProfesional, string Nombres, string Apellidos, string Documento, string Email, string Telefono, DateTime? FechaNacimiento, int Sexo);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] PacienteCreateDto dto)
        {
            try
            {
                if (await _db.Pacientes.AnyAsync(x => x.IdProfesional == dto.IdProfesional && x.Documento == dto.Documento))
                    return RespuestaFactory.Fail("Ya existe un paciente con ese documento para este profesional.");

                var p = new Paciente
                {
                    IdProfesional = dto.IdProfesional,
                    Nombres = dto.Nombres,
                    Apellidos = dto.Apellidos,
                    Documento = dto.Documento,
                    Email = dto.Email ?? "",
                    Telefono = dto.Telefono ?? "",
                    FechaNacimiento = dto.FechaNacimiento,
                    Sexo = (Psicologia.Domain.Tipos.Sexo)dto.Sexo,
                    Estado = Psicologia.Domain.Tipos.Estado.Activo,
                    FechaCreacion = DateTime.UtcNow
                };

                _db.Pacientes.Add(p);
                await _db.SaveChangesAsync();

                // Abrir ficha 1:1 al crear (si tu UI lo requiere así)
                var ficha = new FichaPaciente
                {
                    IdPaciente = p.Id,
                    FechaApertura = DateTime.UtcNow,
                    NivelRiesgoGlobal = Psicologia.Domain.Tipos.NivelRiesgo.Bajo,
                    ConsentimientoFirmado = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.FichasPaciente.Add(ficha);
                await _db.SaveChangesAsync();

                return RespuestaFactory.Ok("Paciente creado con ficha clínica", new { p, ficha }, p.Id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al crear paciente", new[] { ex.Message });
            }
        }

        public record PacienteUpdateDto(string Nombres, string Apellidos, string Documento, string Email, string Telefono, DateTime? FechaNacimiento, int Sexo, int Estado);
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta>> Update(int id, [FromBody] PacienteUpdateDto dto)
        {
            try
            {
                var p = await _db.Pacientes.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return RespuestaFactory.Fail("Paciente no encontrado");

                // validar unicidad doc dentro del profesional
                if (await _db.Pacientes.AnyAsync(x => x.IdProfesional == p.IdProfesional && x.Documento == dto.Documento && x.Id != id))
                    return RespuestaFactory.Fail("Otro paciente con ese documento ya existe con este profesional.");

                p.Nombres = dto.Nombres;
                p.Apellidos = dto.Apellidos;
                p.Documento = dto.Documento;
                p.Email = dto.Email ?? "";
                p.Telefono = dto.Telefono ?? "";
                p.FechaNacimiento = dto.FechaNacimiento;
                p.Sexo = (Psicologia.Domain.Tipos.Sexo)dto.Sexo;
                p.Estado = (Psicologia.Domain.Tipos.Estado)dto.Estado;
                p.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Paciente actualizado", p, p.Id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al actualizar paciente", new[] { ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var p = await _db.Pacientes.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return RespuestaFactory.Fail("Paciente no encontrado");

                _db.Pacientes.Remove(p);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Paciente eliminado", id: id);
            }
            catch (Exception ex)
            {
                return RespuestaFactory.Fail("Error al eliminar paciente", new[] { ex.Message });
            }
        }

        // Para combos (pantallas)
        [HttpGet("combo")]
        public async Task<ActionResult<IEnumerable<object>>> Combo([FromQuery] int? idProfesional)
        {
            var q = _db.Pacientes.AsNoTracking().AsQueryable();
            if (idProfesional.HasValue) q = q.Where(x => x.IdProfesional == idProfesional.Value);
            var data = await q.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres).Select(x => new { x.Id, Nombre = x.Apellidos + " " + x.Nombres }).ToListAsync();
            return Ok(data);
        }
    }
}
