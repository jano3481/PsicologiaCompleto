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
    public class AdjuntosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdjuntosController(AppDbContext db) => _db = db;

        [HttpGet("by-paciente/{idPaciente:int}")]
        public async Task<ActionResult<IEnumerable<Adjunto>>> ByPaciente(int idPaciente)
            => Ok(await _db.Adjuntos.AsNoTracking().Where(x => x.IdPaciente == idPaciente).OrderByDescending(x => x.FechaCreacion).ToListAsync());

        public record AdjuntoCreateDto(int IdPaciente, int? IdSesion, int? IdFichaPaciente, string Nombre, string Ruta, string ContentType, long TamanoBytes, bool EsPrivado, string Observacion, string HashContenido);

        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] AdjuntoCreateDto dto)
        {
            try
            {
                if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.IdPaciente))
                    return RespuestaFactory.Fail("Paciente no existe");

                var a = new Adjunto
                {
                    IdPaciente = dto.IdPaciente,
                    IdSesion = dto.IdSesion,
                    IdFichaPaciente = dto.IdFichaPaciente,
                    Nombre = dto.Nombre,
                    Ruta = dto.Ruta,
                    ContentType = dto.ContentType,
                    TamanoBytes = dto.TamanoBytes,
                    EsPrivado = dto.EsPrivado,
                    Observacion = dto.Observacion ?? "",
                    HashContenido = dto.HashContenido ?? "",
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Adjuntos.Add(a);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Adjunto registrado", a, a.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear adjunto", new[] { ex.Message }); }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var a = await _db.Adjuntos.FirstOrDefaultAsync(x => x.Id == id);
                if (a is null) return RespuestaFactory.Fail("Adjunto no encontrado");
                _db.Adjuntos.Remove(a);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Adjunto eliminado", id: id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al eliminar adjunto", new[] { ex.Message }); }
        }
    }
}
