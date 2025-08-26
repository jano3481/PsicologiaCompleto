using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Psicologia.ApiService.Data;
using Psicologia.ApiService.Services;
using Psicologia.ApiService.Utilidades;
using Psicologia.Domain.Entidades.Negocio;
using Psicologia.Domain.Tipos;
using System.Text;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IAController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly OpenAiService _ia;
        public IAController(AppDbContext db, OpenAiService ia) { _db = db; _ia = ia; }

        // --- Historia clínica resumida (no persiste) ---
        [HttpGet("pacientes/{idPaciente:int}/resumen-historia")]
        public async Task<ActionResult<object>> ResumenHistoria(int idPaciente)
        {
            var p = await _db.Pacientes.AsNoTracking()
                .Include(x => x.Ficha)
                .Include(x => x.Sesiones).ThenInclude(s => s.Nota)
                .FirstOrDefaultAsync(x => x.Id == idPaciente);
            if (p is null) return NotFound("Paciente no existe");

            var historia = new StringBuilder();
            historia.AppendLine($"Motivo: {p.Ficha?.MotivoConsulta}");
            historia.AppendLine($"Historia problema: {p.Ficha?.HistoriaProblema}");
            historia.AppendLine($"Antecedentes: {p.Ficha?.AntecedentesMedicos} / {p.Ficha?.AntecedentesFamiliares}");
            historia.AppendLine("Sesiones (últimas 5):");
            foreach (var s in p.Sesiones.OrderByDescending(x => x.FechaInicio).Take(5))
            {
                historia.AppendLine($"- {s.FechaInicio:yyyy-MM-dd}: {s.Nota?.Analisis}");
            }

            var resumen = await _ia.ResumirHistoriaAsync(historia.ToString());
            return Ok(new { paciente = new { p.Id, Nombre = $"{p.Nombres} {p.Apellidos}" }, resumen });
        }

        // --- Patrones de evolución (no persiste) ---
        [HttpGet("pacientes/{idPaciente:int}/patrones-evolucion")]
        public async Task<ActionResult<object>> PatronesEvolucion(int idPaciente)
        {
            var p = await _db.Pacientes.AsNoTracking()
                .Include(x => x.Sesiones).ThenInclude(s => s.Nota)
                .FirstOrDefaultAsync(x => x.Id == idPaciente);
            if (p is null) return NotFound("Paciente no existe");

            var notas = string.Join("\n", p.Sesiones
                .OrderBy(x => x.FechaInicio)
                .Select(s => $"{s.FechaInicio:yyyy-MM-dd}: S:{s.Nota?.Subjetivo} O:{s.Nota?.Objetivo} A:{s.Nota?.Analisis} P:{s.Nota?.Plan}"));

            var outText = await _ia.DetectarPatronesEvolucionAsync(notas);
            return Ok(new { paciente = new { p.Id, Nombre = $"{p.Nombres} {p.Apellidos}" }, patrones = outText });
        }

        // --- Sugerir tests según síntomas (no persiste) ---
        public record TestsIn(string Sintomas);
        [HttpPost("tests/sugerir")]
        public async Task<ActionResult<Respuesta>> SugerirTests([FromBody] TestsIn body)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(body.Sintomas))
                    return RespuestaFactory.Fail("Debes enviar 'Sintomas'.");

                var texto = await _ia.SugerirTestsAsync(body.Sintomas);
                return RespuestaFactory.Ok("Tests sugeridos", texto);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error IA (tests)", new[] { ex.Message }); }
        }

        // --- Detección de riesgo genérica (no persiste) ---
        public record RiesgoIn(string Texto);
        [HttpPost("riesgo/detectar")]
        public async Task<ActionResult<Respuesta>> DetectarRiesgo([FromBody] RiesgoIn body)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(body.Texto))
                    return RespuestaFactory.Fail("Debes enviar 'Texto'.");

                var r = await _ia.DetectarRiesgoAsync(body.Texto);
                return RespuestaFactory.Ok("Evaluación de riesgo", new { r.Nivel, r.Razones, r.BanderaInmediata });
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error IA (riesgo)", new[] { ex.Message }); }
        }

        // --- Detección de riesgo y creación automática de alerta en una sesión ---
        public record RiesgoSesionIn(string Texto, bool CrearAlerta = true);
        [HttpPost("sesiones/{idSesion:int}/riesgo/detectar-y-registrar")]
        public async Task<ActionResult<Respuesta>> DetectarYCrearAlerta(int idSesion, [FromBody] RiesgoSesionIn body)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var ses = await _db.Sesiones.FirstOrDefaultAsync(x => x.Id == idSesion);
                if (ses is null) return RespuestaFactory.Fail("Sesión no existe");

                var r = await _ia.DetectarRiesgoAsync(body.Texto);
                if (!body.CrearAlerta)
                    return RespuestaFactory.Ok("Riesgo analizado (sin crear alerta)", new { r.Nivel, r.Razones, r.BanderaInmediata });

                var nivel = r.Nivel switch
                {
                    "critico" => NivelRiesgo.Critico,
                    "alto" => NivelRiesgo.Alto,
                    "moderado" => NivelRiesgo.Moderado,
                    "bajo" => NivelRiesgo.Bajo,
                    _ => NivelRiesgo.Bajo
                };

                var alerta = new AlertaRiesgo
                {
                    IdSesion = ses.Id,
                    Nivel = nivel,
                    TextoDetectado = string.Join(" | ", r.Razones ?? Array.Empty<string>()),
                    DetectadoPorIA = true,
                    AccionTomada = "",
                    FechaCreacion = DateTime.UtcNow
                };
                _db.AlertasRiesgo.Add(alerta);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return RespuestaFactory.Ok("Riesgo detectado y alerta registrada", new { r.Nivel, r.Razones, alertaId = alerta.Id }, alerta.Id);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return RespuestaFactory.Fail("Error IA (riesgo y alerta)", new[] { ex.Message });
            }
        }
    }
}
