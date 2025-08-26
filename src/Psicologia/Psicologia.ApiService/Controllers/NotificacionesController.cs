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
    public class NotificacionesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NotificacionesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notificacion>>> Get([FromQuery] int? estado, [FromQuery] DateTime? hasta)
        {
            var q = _db.Notificaciones.AsNoTracking().AsQueryable();
            if (estado.HasValue) q = q.Where(x => (int)x.Estado == estado);
            if (hasta.HasValue) q = q.Where(x => x.ProgramadaPara <= hasta);
            return Ok(await q.OrderBy(x => x.ProgramadaPara).ToListAsync());
        }

        public record NotificacionCreateDto(int? IdPaciente, int? IdProfesional, int? IdCita, int Canal, string Destino, string Mensaje, DateTime ProgramadaPara);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Create([FromBody] NotificacionCreateDto dto)
        {
            try
            {
                var n = new Notificacion
                {
                    IdPaciente = dto.IdPaciente,
                    IdProfesional = dto.IdProfesional,
                    IdCita = dto.IdCita,
                    Canal = (CanalNotificacion)dto.Canal,
                    Destino = dto.Destino,
                    Mensaje = dto.Mensaje,
                    ProgramadaPara = dto.ProgramadaPara,
                    Estado = EstadoNotificacion.Programada,
                    Intentos = 0,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Notificaciones.Add(n);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Notificación programada", n, n.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al programar notificación", new[] { ex.Message }); }
        }

        [HttpPut("{id:int}/marcar-enviada")]
        public async Task<ActionResult<Respuesta>> MarcarEnviada(int id)
        {
            try
            {
                var n = await _db.Notificaciones.FirstOrDefaultAsync(x => x.Id == id);
                if (n is null) return RespuestaFactory.Fail("Notificación no encontrada");
                n.Estado = EstadoNotificacion.Enviada;
                n.Intentos += 1;
                n.FechaModificacion = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Notificación marcada como enviada", n, n.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al marcar enviada", new[] { ex.Message }); }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PagosController(AppDbContext db) => _db = db;

        [HttpGet("by-cita/{idCita:int}")]
        public async Task<ActionResult<IEnumerable<Pago>>> ByCita(int idCita)
            => Ok(await _db.Pagos.AsNoTracking().Where(x => x.IdCita == idCita).OrderByDescending(x => x.FechaPago).ToListAsync());

        public record PagoCreateDto(int IdCita, decimal Monto, int Metodo, string ReferenciaTransaccion, string ComprobanteUrl);
        [HttpPost]
        public async Task<ActionResult<Respuesta>> Registrar([FromBody] PagoCreateDto dto)
        {
            try
            {
                if (!await _db.Citas.AnyAsync(x => x.Id == dto.IdCita))
                    return RespuestaFactory.Fail("Cita no existe");

                var p = new Pago
                {
                    IdCita = dto.IdCita,
                    Monto = dto.Monto,
                    Moneda = "USD",
                    Estado = EstadoPago.Pagado,
                    Metodo = (MetodoPago)dto.Metodo,
                    FechaPago = DateTime.UtcNow,
                    ReferenciaTransaccion = dto.ReferenciaTransaccion ?? "",
                    ComprobanteUrl = dto.ComprobanteUrl ?? "",
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Pagos.Add(p);

                var cita = await _db.Citas.FirstAsync(x => x.Id == dto.IdCita);
                cita.EstadoPago = EstadoPago.Pagado;
                await _db.SaveChangesAsync();

                return RespuestaFactory.Ok("Pago registrado", new { p, cita.EstadoPago }, p.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al registrar pago", new[] { ex.Message }); }
        }
    }
}
