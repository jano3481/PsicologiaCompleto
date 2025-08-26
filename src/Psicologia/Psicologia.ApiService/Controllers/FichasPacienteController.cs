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
    public class FichasPacienteController : ControllerBase
    {
        private readonly AppDbContext _db;
        public FichasPacienteController(AppDbContext db) => _db = db;

        [HttpGet("by-paciente/{idPaciente:int}")]
        public async Task<ActionResult<FichaPaciente>> GetByPaciente(int idPaciente)
        {
            var ficha = await _db.FichasPaciente.AsNoTracking()
                .Include(x => x.Diagnosticos)
                .FirstOrDefaultAsync(x => x.IdPaciente == idPaciente);
            return ficha is null ? NotFound() : Ok(ficha);
        }

        public record FichaUpdateDto(string MotivoConsulta, string HistoriaProblema, string AntecedentesMedicos, string AntecedentesFamiliares, string AntecedentesEscolares, string AntecedentesLaborales, string PlanTratamiento, string ObjetivosTratamiento, int NivelRiesgoGlobal, bool ConsentimientoFirmado, DateTime? FechaCierre);

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta>> Update(int id, [FromBody] FichaUpdateDto dto)
        {
            try
            {
                var f = await _db.FichasPaciente.FirstOrDefaultAsync(x => x.Id == id);
                if (f is null) return RespuestaFactory.Fail("Ficha no encontrada");

                f.MotivoConsulta = dto.MotivoConsulta ?? "";
                f.HistoriaProblema = dto.HistoriaProblema ?? "";
                f.AntecedentesMedicos = dto.AntecedentesMedicos ?? "";
                f.AntecedentesFamiliares = dto.AntecedentesFamiliares ?? "";
                f.AntecedentesEscolares = dto.AntecedentesEscolares ?? "";
                f.AntecedentesLaborales = dto.AntecedentesLaborales ?? "";
                f.PlanTratamiento = dto.PlanTratamiento ?? "";
                f.ObjetivosTratamiento = dto.ObjetivosTratamiento ?? "";
                f.NivelRiesgoGlobal = (NivelRiesgo)dto.NivelRiesgoGlobal;
                f.ConsentimientoFirmado = dto.ConsentimientoFirmado;
                f.FechaCierre = dto.FechaCierre;
                f.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Ficha actualizada", f, f.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al actualizar ficha", new[] { ex.Message }); }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosticosClinicosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DiagnosticosClinicosController(AppDbContext db) => _db = db;

        [HttpGet("by-ficha/{idFicha:int}")]
        public async Task<ActionResult<IEnumerable<DiagnosticoClinico>>> ByFicha(int idFicha)
            => Ok(await _db.DiagnosticosClinicos.AsNoTracking().Where(x => x.IdFichaPaciente == idFicha).OrderByDescending(x => x.Fecha).ToListAsync());

        public record DxCreateDto(int IdFichaPaciente, string CodigoCIE10, string Descripcion, int Tipo, DateTime? Fecha);

        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] DxCreateDto dto)
        {
            try
            {
                if (!await _db.FichasPaciente.AnyAsync(x => x.Id == dto.IdFichaPaciente))
                    return RespuestaFactory.Fail("Ficha clínica no existe");

                var dx = new DiagnosticoClinico
                {
                    IdFichaPaciente = dto.IdFichaPaciente,
                    CodigoCIE10 = dto.CodigoCIE10 ?? "",
                    Descripcion = dto.Descripcion,
                    Tipo = (TipoDiagnostico)dto.Tipo,
                    Fecha = dto.Fecha ?? DateTime.UtcNow,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.DiagnosticosClinicos.Add(dx);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Diagnóstico creado", dx, dx.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al crear diagnóstico", new[] { ex.Message }); }
        }

        public record DxUpdateDto(string CodigoCIE10, string Descripcion, int Tipo, DateTime Fecha);

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta>> Update(int id, [FromBody] DxUpdateDto dto)
        {
            try
            {
                var dx = await _db.DiagnosticosClinicos.FirstOrDefaultAsync(x => x.Id == id);
                if (dx is null) return RespuestaFactory.Fail("Diagnóstico no encontrado");

                dx.CodigoCIE10 = dto.CodigoCIE10 ?? "";
                dx.Descripcion = dto.Descripcion;
                dx.Tipo = (TipoDiagnostico)dto.Tipo;
                dx.Fecha = dto.Fecha;
                dx.FechaModificacion = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Diagnóstico actualizado", dx, dx.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al actualizar diagnóstico", new[] { ex.Message }); }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var dx = await _db.DiagnosticosClinicos.FirstOrDefaultAsync(x => x.Id == id);
                if (dx is null) return RespuestaFactory.Fail("Diagnóstico no encontrado");

                _db.DiagnosticosClinicos.Remove(dx);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Diagnóstico eliminado", id: id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al eliminar diagnóstico", new[] { ex.Message }); }
        }
    }
}
