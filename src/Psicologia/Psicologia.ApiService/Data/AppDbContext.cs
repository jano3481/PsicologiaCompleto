using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Psicologia.Domain.Entidades;
using Psicologia.Domain.Entidades.Identity;
using Psicologia.Domain.Entidades.Negocio;
using System.Security.Principal;

namespace Psicologia.ApiService.Data
{
    public class AppDbContext : IdentityDbContext<Usuario, Rol, int, UsuarioReclamo, UsuarioRol, UsuarioAcceso, RolReclamo, UsuarioToken>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // Charset/Collation MySQL
            b.HasCharSet("utf8mb4").UseCollation("utf8mb4_general_ci");

            // ====== Identity (tablas y columnas) ======
            // ====== Tu dominio (si ya tienes configs separadas) ======
            b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        // Tu dominio
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Rol> Rols => Set<Rol>();
        public DbSet<UsuarioRol> UsuarioRoles => Set<UsuarioRol>();

        public DbSet<Paciente> Pacientes => Set<Paciente>();
        public DbSet<Profesional> Profesionales => Set<Profesional>();
        public DbSet<Cita> Citas => Set<Cita>();
        public DbSet<Sesion> Sesiones => Set<Sesion>();
        public DbSet<FichaPaciente> FichasPaciente => Set<FichaPaciente>();

        public DbSet<DiagnosticoClinico> DiagnosticosClinicos => Set<DiagnosticoClinico>();
        public DbSet<Videoconsulta> Videoconsultas => Set<Videoconsulta>();
        public DbSet<NotaSesion> NotasSesion => Set<NotaSesion>();
        public DbSet<SugerenciaIA> SugerenciasIA => Set<SugerenciaIA>();
        public DbSet<Adjunto> Adjuntos => Set<Adjunto>();
        public DbSet<MaterialApoyo> MaterialesApoyo => Set<MaterialApoyo>();
        public DbSet<AsignacionMaterial> AsignacionesMaterial => Set<AsignacionMaterial>();
        public DbSet<TareaPaciente> TareasPaciente => Set<TareaPaciente>();
        public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<PermisoCompartidoRegistro> PermisosCompartidos => Set<PermisoCompartidoRegistro>();
        public DbSet<SupervisionCaso> SupervisionesCaso => Set<SupervisionCaso>();
        public DbSet<AlertaRiesgo> AlertasRiesgo => Set<AlertaRiesgo>();



    }
}
