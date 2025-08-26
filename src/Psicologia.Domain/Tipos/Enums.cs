using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Psicologia.Domain.Tipos
{
    public enum Sexo { NoEspecificado = 0, Femenino = 1, Masculino = 2, Otro = 3 }
    public enum EstadoCita { Programada = 0, Confirmada = 1, Completada = 2, Cancelada = 3, NoAsistio = 4 }
    public enum Estado { Activo = 0, Inactivo = 1, Otros = 2 }
    public enum Roles { Admin = 1, Cliente = 2, Otros = 3 }
    public enum ModoAtencion { Presencial, Online }
    public enum EstadoPago { Pendiente, Pagado, Reembolsado, Fallido }
    public enum MetodoPago { Tarjeta, Transferencia, Efectivo, Link }
    public enum ProveedorVideo { Zoom, GoogleMeet, Jitsi }
    public enum EstadoVideoconsulta { Creada, Iniciada, Finalizada, Cancelada }
    public enum CanalNotificacion { Email, SMS, WhatsApp }
    public enum EstadoNotificacion { Programada, Enviada, Error }
    public enum TipoDiagnostico { Presuntivo, Diferencial, Confirmado }
    public enum TipoPregunta { Unica, Multiple, Numerica, Likert }
    public enum TipoPuntuacion { Suma, Promedio, Personalizada }
    public enum NivelRiesgo { Bajo, Moderado, Alto, Critico }
    public enum PermisoCompartido { SoloLectura, LecturaEscritura }
    public enum TipoSugerenciaIA { ResumenHistoria, Patrones, HipotesisDx, NotaSOAP, Intervencion }

}
