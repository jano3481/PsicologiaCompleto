using DTOs;

namespace Psicologia.ApiService.Utilidades
{
    public static class RespuestaFactory
    {
        public static Respuesta Ok(string msg = "Operación exitosa", object obj = null, int? id = null)
            => new Respuesta { Op = true, Error = false, Msg = msg, Mensaje = msg, Objeto = obj, IdRespuesta = id, Tipo = "success", Icon = "check" };

        public static Respuesta Fail(string msg, IEnumerable<string> mensajes = null, object obj = null)
            => new Respuesta { Op = false, Error = true, Msg = msg, Mensaje = msg, Mensajes = mensajes?.ToList() ?? new List<string>(), Objeto = obj, Tipo = "error", Icon = "alert" };
    }
}
