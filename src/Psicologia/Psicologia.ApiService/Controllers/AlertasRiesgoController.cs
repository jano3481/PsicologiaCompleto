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
    public class AlertasRiesgoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AlertasRiesgoController(AppDbContext db) => _db = db;

        [HttpGet("by-sesion/{idSesion:int}")]
        public async Task<ActionResult<IEnumerable<AlertaRiesgo>>> BySesion(int idSesion)
            => Ok(await _db.AlertasRiesgo.AsNoTracking().Where(x => x.IdSesion == idSesion).ToListAsync());

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var a = await _db.AlertasRiesgo.FirstOrDefaultAsync(x => x.Id == id);
                if (a is null) return RespuestaFactory.Fail("Alerta no encontrada");
                _db.AlertasRiesgo.Remove(a);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Alerta eliminada", id: id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al eliminar alerta", new[] { ex.Message }); }
        }
    }
}
