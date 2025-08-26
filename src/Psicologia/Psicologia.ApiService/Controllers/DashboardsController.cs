using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Psicologia.ApiService.Data;
using Psicologia.Domain.Tipos;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DashboardsController(AppDbContext db) => _db = db;

        [HttpGet("resumen-profesional/{idProfesional:int}")]
        public async Task<ActionResult<object>> ResumenProfesional(int idProfesional, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var start = desde ?? DateTime.UtcNow.AddMonths(-1);
            var end = hasta ?? DateTime.UtcNow;

            var pacientesActivos = await _db.Pacientes.CountAsync(x => x.IdProfesional == idProfesional && x.Estado == Estado.Activo);
            var citasCompletadas = await _db.Citas.CountAsync(x => x.IdProfesional == idProfesional && x.Estado == EstadoCita.Completada && x.FechaInicio >= start && x.FechaFin <= end);
            var noShows = await _db.Citas.CountAsync(x => x.IdProfesional == idProfesional && x.Estado == EstadoCita.NoAsistio && x.FechaInicio >= start && x.FechaFin <= end);
            var ingresos = await _db.Pagos.Where(x => _db.Citas.Any(c => c.Id == x.IdCita && c.IdProfesional == idProfesional && c.FechaInicio >= start && c.FechaFin <= end)).SumAsync(x => (decimal?)x.Monto) ?? 0m;
            var alertasAltas = await _db.AlertasRiesgo.CountAsync(x => x.Sesion.IdProfesional == idProfesional && (x.Nivel == NivelRiesgo.Alto || x.Nivel == NivelRiesgo.Critico) && x.Sesion.FechaInicio >= start && x.Sesion.FechaInicio <= end);

            return Ok(new { pacientesActivos, citasCompletadas, noShows, ingresos, alertasAltas, periodo = new { start, end } });
        }

        [HttpGet("pendientes-paciente/{idPaciente:int}")]
        public async Task<ActionResult<object>> PendientesPaciente(int idPaciente)
        {
            var tareasPend = await _db.TareasPaciente.CountAsync(x => x.IdPaciente == idPaciente && !x.Completada);
            var asignPend = await _db.AsignacionesMaterial.CountAsync(x => x.IdPaciente == idPaciente && !x.Completado);
            var citasFuturas = await _db.Citas.CountAsync(x => x.IdPaciente == idPaciente && x.FechaInicio > DateTime.UtcNow && x.Estado != EstadoCita.Cancelada);
            return Ok(new { tareasPend, asignPend, citasFuturas });
        }
    }
}
