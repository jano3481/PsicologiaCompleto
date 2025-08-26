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
    public class CitasController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CitasController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> Get([FromQuery] int? idProfesional, [FromQuery] int? idPaciente, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var q = _db.Citas.AsNoTracking().Include(x => x.Videoconsulta).AsQueryable();
            if (idProfesional.HasValue) q = q.Where(x => x.IdProfesional == idProfesional);
            if (idPaciente.HasValue) q = q.Where(x => x.IdPaciente == idPaciente);
            if (desde.HasValue) q = q.Where(x => x.FechaInicio >= desde);
            if (hasta.HasValue) q = q.Where(x => x.FechaFin <= hasta);

            var data = await q.OrderBy(x => x.FechaInicio).Select(x => new
            {
                x.Id,
                x.IdPaciente,
                x.IdProfesional,
                x.FechaInicio,
                x.FechaFin,
                x.Estado,
                x.Modo,
                x.Monto,
                x.EstadoPago,
                Video = x.Videoconsulta == null ? null : new { x.Videoconsulta.Id, x.Videoconsulta.Proveedor, x.Videoconsulta.JoinUrl }
            }).ToListAsync();

            return Ok(data);
        }

        public record CitaCreateDto(int IdPaciente, int IdProfesional, DateTime FechaInicio, DateTime FechaFin, int Modo, decimal? Monto, bool CrearVideoconsulta, int? ProveedorVideo, bool CrearRecordatorios, string EmailPaciente, string WhatsAppPaciente, bool RequierePrepago, decimal? MontoAPagar);

        [HttpPost("programar")]
        public async Task<ActionResult<Respuesta>> Programar([FromBody] CitaCreateDto dto)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.IdPaciente))
                    return RespuestaFactory.Fail("Paciente no existe");
                if (!await _db.Profesionales.AnyAsync(x => x.Id == dto.IdProfesional))
                    return RespuestaFactory.Fail("Profesional no existe");
                if (dto.FechaFin <= dto.FechaInicio)
                    return RespuestaFactory.Fail("Rango de fechas inválido");

                var overlap = await _db.Citas.AnyAsync(x =>
                    x.IdProfesional == dto.IdProfesional &&
                    x.FechaInicio < dto.FechaFin && dto.FechaInicio < x.FechaFin &&
                    x.Estado != EstadoCita.Cancelada);
                if (overlap) return RespuestaFactory.Fail("Conflicto: el profesional ya tiene una cita en ese horario.");

                var cita = new Cita
                {
                    IdPaciente = dto.IdPaciente,
                    IdProfesional = dto.IdProfesional,
                    FechaInicio = dto.FechaInicio,
                    FechaFin = dto.FechaFin,
                    Estado = EstadoCita.Programada,
                    Modo = (ModoAtencion)dto.Modo,
                    Monto = dto.Monto,
                    EstadoPago = dto.RequierePrepago ? EstadoPago.Pendiente : EstadoPago.Pagado, // opcional
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Citas.Add(cita);
                await _db.SaveChangesAsync();

                Videoconsulta video = null;
                if (dto.CrearVideoconsulta && ((ModoAtencion)dto.Modo) == ModoAtencion.Online)
                {
                    if (!dto.ProveedorVideo.HasValue)
                        return RespuestaFactory.Fail("Proveedor de video requerido para cita online.");

                    // Simulación del link (integra tu proveedor real)
                    video = new Videoconsulta
                    {
                        IdCita = cita.Id,
                        Proveedor = (ProveedorVideo)dto.ProveedorVideo.Value,
                        IdReunion = $"room-{Guid.NewGuid():N}".Substring(0, 12),
                        JoinUrl = $"https://video.example.com/join/{Guid.NewGuid():N}",
                        HostUrl = $"https://video.example.com/host/{Guid.NewGuid():N}",
                        Estado = EstadoVideoconsulta.Creada,
                        FechaCreacion = DateTime.UtcNow
                    };
                    _db.Videoconsultas.Add(video);
                    await _db.SaveChangesAsync();
                }

                if (dto.CrearRecordatorios)
                {
                    var list = new List<Notificacion>();
                    if (!string.IsNullOrWhiteSpace(dto.EmailPaciente))
                    {
                        list.Add(new Notificacion
                        {
                            IdPaciente = dto.IdPaciente,
                            IdCita = cita.Id,
                            Canal = CanalNotificacion.Email,
                            Destino = dto.EmailPaciente!,
                            Mensaje = $"Recordatorio cita {cita.FechaInicio:dd/MM HH:mm}.",
                            ProgramadaPara = cita.FechaInicio.AddHours(-24),
                            Estado = EstadoNotificacion.Programada,
                            FechaCreacion = DateTime.UtcNow
                        });
                    }
                    if (!string.IsNullOrWhiteSpace(dto.WhatsAppPaciente))
                    {
                        list.Add(new Notificacion
                        {
                            IdPaciente = dto.IdPaciente,
                            IdCita = cita.Id,
                            Canal = CanalNotificacion.WhatsApp,
                            Destino = dto.WhatsAppPaciente!,
                            Mensaje = $"Recordatorio 2h cita {cita.FechaInicio:HH:mm}.",
                            ProgramadaPara = cita.FechaInicio.AddHours(-2),
                            Estado = EstadoNotificacion.Programada,
                            FechaCreacion = DateTime.UtcNow
                        });
                    }
                    _db.Notificaciones.AddRange(list);
                    await _db.SaveChangesAsync();
                }

                if (dto.RequierePrepago && dto.MontoAPagar.HasValue && dto.MontoAPagar.Value > 0)
                {
                    var pago = new Pago
                    {
                        IdCita = cita.Id,
                        Monto = dto.MontoAPagar.Value,
                        Moneda = "USD",
                        Estado = EstadoPago.Pagado,   // si tu checkout es inmediato, si no: Pendiente
                        Metodo = MetodoPago.Link,
                        FechaPago = DateTime.UtcNow,
                        ReferenciaTransaccion = $"PAY-{Guid.NewGuid():N}".Substring(0, 12),
                        FechaCreacion = DateTime.UtcNow
                    };
                    _db.Pagos.Add(pago);
                    cita.EstadoPago = EstadoPago.Pagado;
                    await _db.SaveChangesAsync();
                }

                await tx.CommitAsync();
                return RespuestaFactory.Ok("Cita programada", new { cita, video }, cita.Id);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return RespuestaFactory.Fail("Error al programar cita", new[] { ex.Message });
            }
        }

        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult<Respuesta>> CambiarEstado(int id, [FromQuery] int estado)
        {
            try
            {
                var cita = await _db.Citas.FirstOrDefaultAsync(x => x.Id == id);
                if (cita is null) return RespuestaFactory.Fail("Cita no encontrada");

                cita.Estado = (EstadoCita)estado;
                cita.FechaModificacion = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Estado de cita actualizado", cita, cita.Id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al cambiar estado", new[] { ex.Message }); }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta>> Delete(int id)
        {
            try
            {
                var c = await _db.Citas.FirstOrDefaultAsync(x => x.Id == id);
                if (c is null) return RespuestaFactory.Fail("Cita no encontrada");

                _db.Citas.Remove(c);
                await _db.SaveChangesAsync();
                return RespuestaFactory.Ok("Cita eliminada", id: id);
            }
            catch (Exception ex) { return RespuestaFactory.Fail("Error al eliminar cita", new[] { ex.Message }); }
        }
    }
}
