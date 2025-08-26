using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Psicologia.ApiService.Data;
using Psicologia.ApiService.Services;
using Psicologia.ApiService.Utilidades;
using Psicologia.Domain.Entidades.Negocio;
using Psicologia.Domain.Tipos;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotasSesionController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NotasSesionController(AppDbContext db) => _db = db;

        [HttpGet("{id:int}")]
        public async Task<ActionResult<NotaSesion>> Get(int id)
        {
            var n = await _db.NotasSesion.AsNoTracking().Include(x => x.SugerenciasIA).FirstOrDefaultAsync(x => x.Id == id);
            return n is null ? NotFound() : Ok(n);
        }

        public record NotaUpdateDto(string Subjetivo, string Objetivo, string Analisis, string Plan, string TecnicasAplicadas, string Observaciones);
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta>> Update(int id, [FromBody] NotaUpdateDto dto)
        {
            try
            {
                var n = await _db.NotasSesion.FirstOrDefaultAsync(x => x.Id == id);
                if (n is null) return RespuestaFactory.Fail("Nota no encontrada");

                n.Subjetivo = dto.Subjetivo ?? n.Subjetivo;
                n.Objetivo = dto.Objetivo ?? n.Objetivo;
                n.Analisis = dto.Analisis ?? n.Analisis;
                n.Plan = dto.Plan ?? n.Plan;
                n.TecnicasAplicadas = dto.TecnicasAplicadas ?? n.TecnicasAplicadas;
                n.Observaciones = dto.Observaciones ?? n.Observaciones;
                n.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Nota actualizada", n, n.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al actualizar nota", new[] { ex.Message }); }
        }

        public record SugerenciaCreateDto(int IdNotaSesion, int Tipo, string Contenido, string ModeloUsado, double? ScoreConfianza);
        [HttpPost("{idNota:int}/sugerencias")]
        public async Task<ActionResult<Respuesta>> CrearSugerencia(int idNota, [FromBody] SugerenciaCreateDto dto)
        {
            try
            {
                if (idNota != dto.IdNotaSesion) return RespuestaFactory.Fail("Inconsistencia de IdNotaSesion");
                if (!await _db.NotasSesion.AnyAsync(x => x.Id == dto.IdNotaSesion))
                    return RespuestaFactory.Fail("Nota no existe");

                var s = new SugerenciaIA
                {
                    IdNotaSesion = dto.IdNotaSesion,
                    Tipo = (TipoSugerenciaIA)dto.Tipo,
                    Contenido = dto.Contenido,
                    ModeloUsado = dto.ModeloUsado ?? "",
                    ScoreConfianza = dto.ScoreConfianza,
                    Aprobada = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.SugerenciasIA.Add(s);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Sugerencia registrada", s, s.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear sugerencia", new[] { ex.Message }); }
        }

        [HttpPut("sugerencias/{id:int}/aprobar")]
        public async Task<ActionResult<Respuesta>> Aprobar(int id, [FromQuery] int aprobadoPorUsuarioId)
        {
            try
            {
                var s = await _db.SugerenciasIA.FirstOrDefaultAsync(x => x.Id == id);
                if (s is null) return RespuestaFactory.Fail("Sugerencia no encontrada");
                s.Aprobada = true;
                s.AprobadaPorUsuarioId = aprobadoPorUsuarioId;
                s.FechaAprobacion = DateTime.UtcNow;
                s.FechaModificacion = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Sugerencia aprobada", s, s.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al aprobar sugerencia", new[] { ex.Message }); }
        }

        [HttpPost("{idNota:int}/ia/intervenciones")]
        public async Task<ActionResult<Respuesta>> SugerirIntervenciones(int idNota, [FromServices] OpenAiService ia)
        {
            try
            {
                var n = await _db.NotasSesion.Include(x => x.Sesion).ThenInclude(s => s.Paciente)
                                             .FirstOrDefaultAsync(x => x.Id == idNota);
                if (n is null) return RespuestaFactory.Fail("Nota no encontrada");

                var contexto = $@"Paciente: {n.Sesion.Paciente.Nombres} {n.Sesion.Paciente.Apellidos}.
Subjetivo: {n.Subjetivo}
Objetivo: {n.Objetivo}
Análisis: {n.Analisis}
Plan: {n.Plan}
Técnicas: {n.TecnicasAplicadas}";

                var texto = await ia.SugerirIntervencionesAsync(contexto);
                var sug = new SugerenciaIA
                {
                    IdNotaSesion = n.Id,
                    Tipo = Psicologia.Domain.Tipos.TipoSugerenciaIA.Intervencion,
                    Contenido = texto,
                    ModeloUsado = "openai",
                    ScoreConfianza = null,
                    Aprobada = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.SugerenciasIA.Add(sug);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Intervenciones sugeridas", sug, sug.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error IA (intervenciones)", new[] { ex.Message }); }
        }

        [HttpPost("{idNota:int}/ia/hipotesis-dx")]
        public async Task<ActionResult<Respuesta>> SugerirHipotesisDx(int idNota, [FromServices] OpenAiService ia)
        {
            try
            {
                var n = await _db.NotasSesion.Include(x => x.Sesion).ThenInclude(s => s.Paciente)
                                             .FirstOrDefaultAsync(x => x.Id == idNota);
                if (n is null) return RespuestaFactory.Fail("Nota no encontrada");

                var contexto = $@"Paciente: {n.Sesion.Paciente.Nombres} {n.Sesion.Paciente.Apellidos}.
Resumen clínico (SOAP resumido):
S:{n.Subjetivo}
O:{n.Objetivo}
A:{n.Analisis}
P:{n.Plan}";

                var texto = await ia.SugerirHipotesisDxAsync(contexto);
                var sug = new SugerenciaIA
                {
                    IdNotaSesion = n.Id,
                    Tipo = Psicologia.Domain.Tipos.TipoSugerenciaIA.HipotesisDx,
                    Contenido = texto,
                    ModeloUsado = "openai",
                    Aprobada = false,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.SugerenciasIA.Add(sug);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Hipótesis diagnósticas sugeridas", sug, sug.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error IA (hipótesis Dx)", new[] { ex.Message }); }
        }
    }
}
