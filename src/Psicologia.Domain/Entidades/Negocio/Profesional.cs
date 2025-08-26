using Psicologia.Domain.Abstracciones;
using Psicologia.Domain.Interfaces;
using Psicologia.Domain.Tipos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Psicologia.Domain.Entidades.Negocio
{
    public class Profesional : Entidad, IAuditable
    {
        // FK a Identity Usuario (clave int). Único por profesional.
        public int IdUsuario { get; set; }
        public string NombrePublico { get; set; } = default!;
        public string Especialidad { get; set; } = default!;
        public string RegistroProfesional { get; set; }
        public string Bio { get; set; }
        public string FotoUrl { get; set; }
        public Estado Estado { get; set; } = Estado.Activo;

        // Navegación
        public List<Paciente> Pacientes { get; set; } = new();
        public List<Cita> Citas { get; set; } = new();
        public List<Sesion> Sesiones { get; set; } = new();
        public List<MaterialApoyo> Materiales { get; set; } = new();

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Paciente : Entidad, IAuditable
    {
        // Propietario clínico del expediente (terapeuta responsable).
        // Importante para control de acceso y segmentación de datos.
        public int IdProfesional { get; set; }
        public string Nombres { get; set; } = default!;
        public string Apellidos { get; set; } = default!;
        public string Documento { get; set; } = default!;     // cédula/pasaporte
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Sexo Sexo { get; set; } = Sexo.NoEspecificado;

        public string Direccion { get; set; }
        public string Ocupacion { get; set; }
        public Estado Estado { get; set; } = Estado.Activo;

        // Info de contacto de responsable (población infanto-juvenil)
        public string ResponsableNombre { get; set; }
        public string ResponsableTelefono { get; set; }
        public string ResponsableParentesco { get; set; }

        // Navegación
        public Profesional Profesional { get; set; } = default!;
        public FichaPaciente Ficha { get; set; }
        public List<Cita> Citas { get; set; } = new();
        public List<Sesion> Sesiones { get; set; } = new();
        public List<Adjunto> Adjuntos { get; set; } = new();
        public List<AsignacionMaterial> MaterialesAsignados { get; set; } = new();
        public List<TareaPaciente> Tareas { get; set; } = new();
        public List<Notificacion> Notificaciones { get; set; } = new();

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class FichaPaciente : Entidad, IAuditable
    {
        // 1:1 con Paciente. Contiene el "corpus" de la historia clínica.
        public int IdPaciente { get; set; }

        public DateTime FechaApertura { get; set; } = DateTime.UtcNow;
        public DateTime? FechaCierre { get; set; }
        public string MotivoConsulta { get; set; }
        public string HistoriaProblema { get; set; }
        public string AntecedentesMedicos { get; set; }
        public string AntecedentesFamiliares { get; set; }
        public string AntecedentesEscolares { get; set; }
        public string AntecedentesLaborales { get; set; }
        public string PlanTratamiento { get; set; }
        public string ObjetivosTratamiento { get; set; }
        public NivelRiesgo NivelRiesgoGlobal { get; set; } = NivelRiesgo.Bajo;
        public bool ConsentimientoFirmado { get; set; }

        // Diagnósticos múltiples (presuntivo, diferencial, confirmado)
        public List<DiagnosticoClinico> Diagnosticos { get; set; } = new();

        public Paciente Paciente { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class DiagnosticoClinico : Entidad, IAuditable
    {
        public int IdFichaPaciente { get; set; }
        public string CodigoCIE10 { get; set; }   // Se permite nulo si no se usa codificación
        public string Descripcion { get; set; } = default!;
        public TipoDiagnostico Tipo { get; set; } = TipoDiagnostico.Presuntivo;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public FichaPaciente Ficha { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Cita : Entidad, IAuditable
    {
        // La cita es la unidad de agenda/reserva. Puede o no derivar en Sesión.
        public int IdPaciente { get; set; }
        public int IdProfesional { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoCita Estado { get; set; } = EstadoCita.Programada;
        public ModoAtencion Modo { get; set; } = ModoAtencion.Presencial;

        public string Ubicacion { get; set; }         // dirección/consultorio si es presencial
        public string NotasPrivadas { get; set; }

        // Pago de la cita (si se cobra por reserva o antes de confirmar)
        public decimal? Monto { get; set; }
        public EstadoPago EstadoPago { get; set; } = EstadoPago.Pendiente;
        public MetodoPago? MetodoPago { get; set; }

        // Videoconsulta (1:1 opcional)
        public Videoconsulta Videoconsulta { get; set; }

        // Enlace con sesión (0..1)
        public Sesion Sesion { get; set; }

        public Paciente Paciente { get; set; } = default!;
        public Profesional Profesional { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Videoconsulta : Entidad, IAuditable
    {
        // Se guarda separado para permitir control de estados y reintentos.
        public int IdCita { get; set; }
        public ProveedorVideo Proveedor { get; set; }
        public string IdReunion { get; set; } = default!;   // id/room/meetingKey
        public string JoinUrl { get; set; } = default!;     // url de acceso (paciente)
        public string HostUrl { get; set; }                // url del host/terapeuta
        public string Password { get; set; }
        public EstadoVideoconsulta Estado { get; set; } = EstadoVideoconsulta.Creada;
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? DuracionMin { get; set; }
        public string GrabacionUrl { get; set; }

        public Cita Cita { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Sesion : Entidad, IAuditable
    {
        public int IdPaciente { get; set; }
        public int IdProfesional { get; set; }
        public int? IdCita { get; set; }   // puede originarse sin reserva previa

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int? DuracionMin { get; set; }
        public bool Asistio { get; set; } = true;

        // Nota SOAP (1:1)
        public NotaSesion Nota { get; set; }

        // Alertas de riesgo detectadas en esta sesión
        public List<AlertaRiesgo> Alertas { get; set; } = new();

        public Paciente Paciente { get; set; } = default!;
        public Profesional Profesional { get; set; } = default!;
        public Cita Cita { get; set; }

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class NotaSesion : Entidad, IAuditable
    {
        // Estructura SOAP para estandarizar el registro clínico de cada sesión.
        public int IdSesion { get; set; }
        public string Subjetivo { get; set; }  // percepción del paciente, autorreportes
        public string Objetivo { get; set; }   // observables, resultados de escalas internas, etc.
        public string Analisis { get; set; }   // formulación clínica/hipótesis del terapeuta
        public string Plan { get; set; }       // tareas para casa, próximas intervenciones

        public string TecnicasAplicadas { get; set; } // resumen libre
        public string Observaciones { get; set; }

        // Registro de recomendaciones/ayuda de IA asociado a esta nota
        public List<SugerenciaIA> SugerenciasIA { get; set; } = new();

        public Sesion Sesion { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class SugerenciaIA : Entidad, IAuditable
    {
        public int IdNotaSesion { get; set; }
        public TipoSugerenciaIA Tipo { get; set; }
        public string Contenido { get; set; } = default!;   // texto generado por IA
        public string ModeloUsado { get; set; }            // trazabilidad
        public double? ScoreConfianza { get; set; }         // para ranking
        public bool Aprobada { get; set; } = false;         // el profesional debe validar antes de guardar definitivamente
        public int? AprobadaPorUsuarioId { get; set; }
        public DateTime? FechaAprobacion { get; set; }

        public NotaSesion Nota { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Adjunto : Entidad, IAuditable
    {
        // Se adjunta siempre al paciente; opcionalmente a una sesión o a la ficha.
        public int IdPaciente { get; set; }
        public int? IdSesion { get; set; }
        public int? IdFichaPaciente { get; set; }

        public string Nombre { get; set; } = default!;
        public string Ruta { get; set; } = default!;         // path/URL donde está almacenado
        public string ContentType { get; set; } = default!;
        public long TamanoBytes { get; set; }
        public string Observacion { get; set; }
        public bool EsPrivado { get; set; } = true;          // controla acceso en portal del paciente
        public string HashContenido { get; set; }           // deduplicación/verificación

        public Paciente Paciente { get; set; } = default!;
        public Sesion Sesion { get; set; }
        public FichaPaciente Ficha { get; set; }

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class MaterialApoyo : Entidad, IAuditable
    {
        // Repositorio del profesional (pdf, audio, video o link)
        public int IdProfesional { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; }
        public string UrlRecurso { get; set; } = default!;   // archivo o enlace
        public string TipoRecurso { get; set; }             // "pdf", "video", "link", etc.
        public string Etiquetas { get; set; }               // tags separados por coma
        public bool EsPlantilla { get; set; } = false;
        public Estado Estado { get; set; } = Estado.Activo;

        public Profesional Profesional { get; set; } = default!;
        public List<AsignacionMaterial> Asignaciones { get; set; } = new();

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class AsignacionMaterial : Entidad, IAuditable
    {
        public int IdPaciente { get; set; }
        public int MaterialApoyoId { get; set; }

        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaVencimiento { get; set; }
        public string Instrucciones { get; set; }
        public bool Completado { get; set; } = false;
        public DateTime? FechaCompletado { get; set; }

        public Paciente Paciente { get; set; } = default!;
        public MaterialApoyo Material { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class TareaPaciente : Entidad, IAuditable
    {
        public int IdPaciente { get; set; }
        public int? IdSesion { get; set; }     // tarea asignada desde una sesión
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; }
        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaEntregaDeseada { get; set; }

        public bool Completada { get; set; } = false;
        public DateTime? FechaCompletada { get; set; }
        public string RespuestaTexto { get; set; }
        public string RespuestaArchivoUrl { get; set; }

        public Paciente Paciente { get; set; } = default!;
        public Sesion Sesion { get; set; }

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Notificacion : Entidad, IAuditable
    {
        // Útil para recordatorios de cita, asignaciones, etc.
        public int? IdPaciente { get; set; }
        public int? IdProfesional { get; set; }
        public int? IdCita { get; set; }

        public CanalNotificacion Canal { get; set; }
        public string Destino { get; set; } = default!;      // email o número
        public string Mensaje { get; set; } = default!;
        public DateTime ProgramadaPara { get; set; }
        public EstadoNotificacion Estado { get; set; } = EstadoNotificacion.Programada;
        public int Intentos { get; set; } = 0;
        public string ErrorUltimoIntento { get; set; }

        public Paciente Paciente { get; set; }
        public Profesional Profesional { get; set; }
        public Cita Cita { get; set; }

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class Pago : Entidad, IAuditable
    {
        // Registro financiero de la cita
        public int IdCita { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = "USD";
        public EstadoPago Estado { get; set; } = EstadoPago.Pagado;
        public MetodoPago Metodo { get; set; } = MetodoPago.Link;
        public DateTime FechaPago { get; set; } = DateTime.UtcNow;
        public string ReferenciaTransaccion { get; set; }
        public string ComprobanteUrl { get; set; }

        public Cita Cita { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class PermisoCompartidoRegistro : Entidad, IAuditable
    {
        // Permite que un supervisor u otro terapeuta acceda al caso.
        public int IdPaciente { get; set; }
        public int IdProfesionalOwner { get; set; }      // quien concede
        public int IdProfesionalInvitado { get; set; }   // quien recibe
        public PermisoCompartido Permiso { get; set; } = PermisoCompartido.SoloLectura;
        public DateTime FechaOtorgado { get; set; } = DateTime.UtcNow;
        public DateTime? FechaRevocado { get; set; }

        public Paciente Paciente { get; set; } = default!;
        public Profesional ProfesionalOwner { get; set; } = default!;
        public Profesional ProfesionalInvitado { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class SupervisionCaso : Entidad, IAuditable
    {
        public int IdSupervisor { get; set; }
        public int IdTerapeuta { get; set; }
        public int? IdPaciente { get; set; }
        public int? IdSesion { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Comentarios { get; set; }

        public Profesional Supervisor { get; set; } = default!;
        public Profesional Terapeuta { get; set; } = default!;
        public Paciente Paciente { get; set; }
        public Sesion Sesion { get; set; }

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class AlertaRiesgo : Entidad, IAuditable
    {
        // Si el sistema detecta lenguaje de riesgo o el profesional marca una alerta.
        public int IdSesion { get; set; }
        public NivelRiesgo Nivel { get; set; } = NivelRiesgo.Moderado;
        public string TextoDetectado { get; set; } = default!;
        public bool DetectadoPorIA { get; set; } = false; // true si fue disparada por análisis IA
        public string AccionTomada { get; set; }         // p.ej., derivación, llamada a contacto, etc.

        public Sesion Sesion { get; set; } = default!;

        // Auditoría
        public int? UsuarioCreacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
