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
    public class SesionesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SesionesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> Get([FromQuery] int? idPaciente, [FromQuery] int? idProfesional, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var q = _db.Sesiones.AsNoTracking().Include(x => x.Nota).AsQueryable();
            if (idPaciente.HasValue) q = q.Where(x => x.IdPaciente == idPaciente);
            if (idProfesional.HasValue) q = q.Where(x => x.IdProfesional == idProfesional);
            if (desde.HasValue) q = q.Where(x => x.FechaInicio >= desde);
            if (hasta.HasValue) q = q.Where(x => x.FechaFin <= hasta);

            var data = await q.OrderByDescending(x => x.FechaInicio).Select(x => new
            {
                x.Id,
                x.IdPaciente,
                x.IdProfesional,
                x.IdCita,
                x.FechaInicio,
                x.FechaFin,
                x.DuracionMin,
                x.Asistio,
                Nota = x.Nota == null ? null : new { x.Nota.Id, x.Nota.Subjetivo, x.Nota.Objetivo }
            }).ToListAsync();

            return Ok(data);
        }

        public record SesionCreateDto(int IdPaciente, int IdProfesional, DateTime FechaInicio, DateTime FechaFin, int? IdCita, bool Asistio);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] SesionCreateDto dto)
        {
            try
            {
                if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.IdPaciente))
                    return RespuestaFactory.Fail("Paciente no existe");
                if (!await _db.Profesionales.AnyAsync(x => x.Id == dto.IdProfesional))
                    return RespuestaFactory.Fail("Profesional no existe");
                if (dto.IdCita.HasValue && !await _db.Citas.AnyAsync(x => x.Id == dto.IdCita.Value))
                    return RespuestaFactory.Fail("Cita vinculada no existe");

                var ses = new Sesion
                {
                    IdPaciente = dto.IdPaciente,
                    IdProfesional = dto.IdProfesional,
                    IdCita = dto.IdCita,
                    FechaInicio = dto.FechaInicio,
                    FechaFin = dto.FechaFin,
                    DuracionMin = (int)(dto.FechaFin - dto.FechaInicio).TotalMinutes,
                    Asistio = dto.Asistio,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Sesiones.Add(ses);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Sesión creada", ses, ses.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear sesión", new[] { ex.Message }); }
        }

        public record NotaCreateDto(int IdSesion, string Subjetivo, string Objetivo, string Analisis, string Plan, string TecnicasAplicadas, string Observaciones);
        [HttpPost("{idSesion:int}/nota")]
        public async Task<ActionResult<Respuesta>> CrearNota(int idSesion, [FromBody] NotaCreateDto dto)
        {
            try
            {
                var ses = await _db.Sesiones.Include(x => x.Nota).FirstOrDefaultAsync(x => x.Id == idSesion);
                if (ses is null) return RespuestaFactory.Fail("Sesión no existe");
                if (ses.Nota is not null) return RespuestaFactory.Fail("La sesión ya tiene nota creada");

                var nota = new NotaSesion
                {
                    IdSesion = idSesion,
                    Subjetivo = dto.Subjetivo ?? "",
                    Objetivo = dto.Objetivo ?? "",
                    Analisis = dto.Analisis ?? "",
                    Plan = dto.Plan ?? "",
                    TecnicasAplicadas = dto.TecnicasAplicadas ?? "",
                    Observaciones = dto.Observaciones ?? "",
                    FechaCreacion = DateTime.UtcNow
                };
                _db.NotasSesion.Add(nota);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Nota creada", nota, nota.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear nota", new[] { ex.Message }); }
        }

        public record AlertaCreateDto(int Nivel, string TextoDetectado, bool DetectadoPorIA, string AccionTomada);
        [HttpPost("{idSesion:int}/alerta-riesgo")]
        public async Task<ActionResult<Respuesta>> CrearAlerta(int idSesion, [FromBody] AlertaCreateDto dto)
        {
            try
            {
                if (!await _db.Sesiones.AnyAsync(x => x.Id == idSesion))
                    return RespuestaFactory.Fail("Sesión no existe");

                var alerta = new AlertaRiesgo
                {
                    IdSesion = idSesion,
                    Nivel = (NivelRiesgo)dto.Nivel,
                    TextoDetectado = dto.TextoDetectado,
                    DetectadoPorIA = dto.DetectadoPorIA,
                    AccionTomada = dto.AccionTomada ?? "",
                    FechaCreacion = DateTime.UtcNow
                };
                _db.AlertasRiesgo.Add(alerta);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Alerta registrada", alerta, alerta.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear alerta", new[] { ex.Message }); }
        }

        [HttpPost("{idSesion:int}/ia/soap-draft")]
        public async Task<ActionResult<Respuesta>> GenerarSoapDraft(int idSesion, [FromServices] OpenAiService ia, [FromBody] dynamic payload)
        {
            try
            {
                var ses = await _db.Sesiones
                    .Include(x => x.Paciente)
                    .Include(x => x.Profesional)
                    .Include(x => x.Nota)
                    .FirstOrDefaultAsync(x => x.Id == idSesion);

                if (ses is null) return RespuestaFactory.Fail("Sesión no existe");
                if (ses.Nota is not null) return RespuestaFactory.Fail("La sesión ya tiene una nota creada.");

                string contexto = payload?.contexto ?? $"Paciente: {ses.Paciente?.Nombres} {ses.Paciente?.Apellidos}.";
                var draft = await ia.GenerarBorradorSoapAsync(contexto);

                bool guardar = payload?.guardar == true;
                if (guardar)
                {
                    var nota = new NotaSesion
                    {
                        IdSesion = ses.Id,
                        Subjetivo = draft.Subjetivo,
                        Objetivo = draft.Objetivo,
                        Analisis = draft.Analisis,
                        Plan = draft.Plan,
                        TecnicasAplicadas = draft.Tecnicas ?? "",
                        FechaCreacion = DateTime.UtcNow
                    };
                    _db.NotasSesion.Add(nota);
                    await _db.SaveChangesAsync();
                    return RespuestaFactory.Ok("Borrador SOAP generado y guardado como nota", nota, nota.Id);
                }

                return RespuestaFactory.Ok("Borrador SOAP generado (no guardado)", draft);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error IA (SOAP draft)", new[] { ex.Message }); }
        }
    }
}
