using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class Respuesta : Respuesta<string> { }
    public class Respuesta<T>
    {
        public Respuesta()
        {
            Mensajes = new List<string>();
        }
        public int Adicional2 { get; set; }
        public int? IdRespuesta { get; set; }
        public string Adicional { get; set; }
        public string Tipo { get; set; }
        public T Msg { get; set; }
        public dynamic Objeto { get; set; }
        public dynamic Objeto2 { get; set; }
        public string Icon { get; set; }
        public bool Op { get; set; }
        public string Id { get; set; }
        public string Titulo { get; set; }
        public bool Error { get; set; }
        public string Mensaje { get; set; }
        public List<string> Mensajes { get; set; }
    }
}
