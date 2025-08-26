using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Psicologia.Domain.Entidades;
using Psicologia.Domain.Entidades.Negocio;

namespace Psicologia.ApiService.Data.Configuracion
{

    #region Profesional
    public class ProfesionalConfiguration : IEntityTypeConfiguration<Profesional>
    {
        public void Configure(EntityTypeBuilder<Profesional> b)
        {
            b.ToTable("Profesionales");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdUsuario).IsRequired();

            b.Property(x => x.NombrePublico).HasMaxLength(150).IsRequired();
            b.Property(x => x.Especialidad).HasMaxLength(120).IsRequired();

            b.Property(x => x.RegistroProfesional).HasMaxLength(80);
            b.HasIndex(x => x.RegistroProfesional).IsUnique();

            b.Property(x => x.Bio).HasMaxLength(4000);
            b.Property(x => x.FotoUrl).HasMaxLength(500);

            b.Property(x => x.Estado).HasConversion<int>();

            b.HasIndex(x => x.IdUsuario).IsUnique();

            b.HasMany(x => x.Pacientes)
                .WithOne(x => x.Profesional)
                .HasForeignKey(x => x.IdProfesional)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.Citas)
                .WithOne(x => x.Profesional)
                .HasForeignKey(x => x.IdProfesional)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.Sesiones)
                .WithOne(x => x.Profesional)
                .HasForeignKey(x => x.IdProfesional)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
    #endregion

    #region Paciente
    public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
    {
        public void Configure(EntityTypeBuilder<Paciente> b)
        {
            b.ToTable("Pacientes");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdProfesional).IsRequired();

            b.Property(x => x.Nombres).HasMaxLength(120).IsRequired();
            b.Property(x => x.Apellidos).HasMaxLength(120).IsRequired();

            b.Property(x => x.Documento).HasMaxLength(20).IsRequired();
            b.HasIndex(x => new { x.IdProfesional, x.Documento }).IsUnique();

            b.Property(x => x.Email).HasMaxLength(200);
            b.Property(x => x.Telefono).HasMaxLength(30);

            b.Property(x => x.FechaNacimiento);

            b.Property(x => x.Sexo).HasConversion<int>();
            b.Property(x => x.Direccion).HasMaxLength(300);
            b.Property(x => x.Ocupacion).HasMaxLength(120);
            b.Property(x => x.Estado).HasConversion<int>();

            b.Property(x => x.ResponsableNombre).HasMaxLength(150);
            b.Property(x => x.ResponsableTelefono).HasMaxLength(30);
            b.Property(x => x.ResponsableParentesco).HasMaxLength(80);

            b.HasOne(x => x.Ficha)
             .WithOne(x => x.Paciente)
             .HasForeignKey<FichaPaciente>(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region FichaPaciente
    public class FichaPacienteConfiguration : IEntityTypeConfiguration<FichaPaciente>
    {
        public void Configure(EntityTypeBuilder<FichaPaciente> b)
        {
            b.ToTable("FichasPaciente");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();

            b.Property(x => x.MotivoConsulta).HasMaxLength(2000).HasColumnType("text");
            b.Property(x => x.HistoriaProblema).HasMaxLength(4000).HasColumnType("mediumtext"); // antes: varchar(4000);
            b.Property(x => x.AntecedentesMedicos).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.AntecedentesFamiliares).HasColumnType("mediumtext").HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.AntecedentesEscolares).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.AntecedentesLaborales).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.PlanTratamiento).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.ObjetivosTratamiento).HasColumnType("text").HasMaxLength(2000);

            b.Property(x => x.NivelRiesgoGlobal).HasConversion<int>();
            b.Property(x => x.ConsentimientoFirmado).IsRequired();

            b.HasMany(x => x.Diagnosticos)
             .WithOne(x => x.Ficha)
             .HasForeignKey(x => x.IdFichaPaciente)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region DiagnosticoClinico
    public class DiagnosticoClinicoConfiguration : IEntityTypeConfiguration<DiagnosticoClinico>
    {
        public void Configure(EntityTypeBuilder<DiagnosticoClinico> b)
        {
            b.ToTable("DiagnosticosClinicos");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdFichaPaciente).IsRequired();

            b.Property(x => x.CodigoCIE10).HasMaxLength(20);
            b.Property(x => x.Descripcion).HasMaxLength(1000).IsRequired();
            b.Property(x => x.Tipo).HasConversion<int>();
            b.Property(x => x.Fecha).IsRequired();
        }
    }
    #endregion

    #region Cita
    public class CitaConfiguration : IEntityTypeConfiguration<Cita>
    {
        public void Configure(EntityTypeBuilder<Cita> b)
        {
            b.ToTable("Citas");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();
            b.Property(x => x.IdProfesional).IsRequired();

            b.Property(x => x.FechaInicio).IsRequired();
            b.Property(x => x.FechaFin).IsRequired();

            b.Property(x => x.Estado).HasConversion<int>();
            b.Property(x => x.Modo).HasConversion<int>();

            b.Property(x => x.Ubicacion).HasMaxLength(300);
            b.Property(x => x.NotasPrivadas).HasColumnType("text").HasMaxLength(2000);

            b.Property(x => x.Monto).HasPrecision(12, 2);
            b.Property(x => x.EstadoPago).HasConversion<int>();
            b.Property(x => x.MetodoPago).HasConversion<int>();

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.Citas)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Profesional)
             .WithMany(x => x.Citas)
             .HasForeignKey(x => x.IdProfesional)
             .OnDelete(DeleteBehavior.Restrict);

            // Sesión 1:1 opcional (la clave FK está en Sesion.IdCita)
            b.HasOne(x => x.Sesion)
             .WithOne(x => x.Cita)
             .HasForeignKey<Sesion>(x => x.IdCita)
             .IsRequired(false);
        }
    }
    #endregion

    #region Videoconsulta
    public class VideoconsultaConfiguration : IEntityTypeConfiguration<Videoconsulta>
    {
        public void Configure(EntityTypeBuilder<Videoconsulta> b)
        {
            b.ToTable("Videoconsultas");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdCita).IsRequired();

            b.Property(x => x.Proveedor).HasConversion<int>();
            b.Property(x => x.IdReunion).HasMaxLength(120).IsRequired();
            b.Property(x => x.JoinUrl).HasMaxLength(500).IsRequired();
            b.Property(x => x.HostUrl).HasMaxLength(500);
            b.Property(x => x.Password).HasMaxLength(120);
            b.Property(x => x.GrabacionUrl).HasMaxLength(500);
            b.Property(x => x.Estado).HasConversion<int>();

            b.HasOne(x => x.Cita)
             .WithOne(x => x.Videoconsulta)
             .HasForeignKey<Videoconsulta>(x => x.IdCita)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region Sesion
    public class SesionConfiguration : IEntityTypeConfiguration<Sesion>
    {
        public void Configure(EntityTypeBuilder<Sesion> b)
        {
            b.ToTable("Sesiones");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();
            b.Property(x => x.IdProfesional).IsRequired();

            b.Property(x => x.FechaInicio).IsRequired();
            b.Property(x => x.FechaFin).IsRequired();

            b.Property(x => x.DuracionMin);
            b.Property(x => x.Asistio).IsRequired();

            // Única por cita cuando exista
            b.HasIndex(x => x.IdCita).IsUnique();

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.Sesiones)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Profesional)
             .WithMany(x => x.Sesiones)
             .HasForeignKey(x => x.IdProfesional)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.Alertas)
             .WithOne(x => x.Sesion)
             .HasForeignKey(x => x.IdSesion)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Nota)
             .WithOne(x => x.Sesion)
             .HasForeignKey<NotaSesion>(x => x.IdSesion)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region NotaSesion
    public class NotaSesionConfiguration : IEntityTypeConfiguration<NotaSesion>
    {
        public void Configure(EntityTypeBuilder<NotaSesion> b)
        {
            b.ToTable("NotasSesion");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdSesion).IsRequired();

            b.Property(x => x.Subjetivo).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.Objetivo).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.Analisis).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.Plan).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.TecnicasAplicadas).HasColumnType("text").HasMaxLength(2000);
            b.Property(x => x.Observaciones).HasColumnType("text").HasMaxLength(2000);

            b.HasMany(x => x.SugerenciasIA)
             .WithOne(x => x.Nota)
             .HasForeignKey(x => x.IdNotaSesion)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region SugerenciaIA
    public class SugerenciaIAConfiguration : IEntityTypeConfiguration<SugerenciaIA>
    {
        public void Configure(EntityTypeBuilder<SugerenciaIA> b)
        {
            b.ToTable("SugerenciasIA");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdNotaSesion).IsRequired();
            b.Property(x => x.Tipo).HasConversion<int>().IsRequired();
            b.Property(x => x.Contenido).HasColumnType("longtext").HasMaxLength(8000).IsRequired();
            b.Property(x => x.ModeloUsado).HasMaxLength(120);
            b.Property(x => x.ScoreConfianza);
            b.Property(x => x.Aprobada).IsRequired();
            b.Property(x => x.AprobadaPorUsuarioId);
            b.Property(x => x.FechaAprobacion);
        }
    }
    #endregion

    #region Adjunto
    public class AdjuntoConfiguration : IEntityTypeConfiguration<Adjunto>
    {
        public void Configure(EntityTypeBuilder<Adjunto> b)
        {
            b.ToTable("Adjuntos");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();

            b.Property(x => x.Nombre).HasMaxLength(300).IsRequired();
            b.Property(x => x.Ruta).HasMaxLength(800).IsRequired();
            b.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            b.Property(x => x.TamanoBytes).IsRequired();
            b.Property(x => x.Observacion).HasMaxLength(1000);
            b.Property(x => x.HashContenido).HasMaxLength(128);

            b.Property(x => x.EsPrivado).IsRequired();

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.Adjuntos)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Sesion)
             .WithMany()
             .HasForeignKey(x => x.IdSesion)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasOne(x => x.Ficha)
             .WithMany()
             .HasForeignKey(x => x.IdFichaPaciente)
             .OnDelete(DeleteBehavior.SetNull);
        }
    }
    #endregion

    #region MaterialApoyo
    public class MaterialApoyoConfiguration : IEntityTypeConfiguration<MaterialApoyo>
    {
        public void Configure(EntityTypeBuilder<MaterialApoyo> b)
        {
            b.ToTable("MaterialesApoyo");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdProfesional).IsRequired();

            b.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            b.Property(x => x.Descripcion).HasMaxLength(2000);
            b.Property(x => x.UrlRecurso).HasMaxLength(800).IsRequired();
            b.Property(x => x.TipoRecurso).HasMaxLength(40);
            b.Property(x => x.Etiquetas).HasMaxLength(400);
            b.Property(x => x.EsPlantilla).IsRequired();
            b.Property(x => x.Estado).HasConversion<int>();

            b.HasOne(x => x.Profesional)
             .WithMany(x => x.Materiales)
             .HasForeignKey(x => x.IdProfesional)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region AsignacionMaterial
    public class AsignacionMaterialConfiguration : IEntityTypeConfiguration<AsignacionMaterial>
    {
        public void Configure(EntityTypeBuilder<AsignacionMaterial> b)
        {
            b.ToTable("AsignacionesMaterial");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();
            b.Property(x => x.MaterialApoyoId).IsRequired();

            b.Property(x => x.FechaAsignacion).IsRequired();
            b.Property(x => x.FechaVencimiento);
            b.Property(x => x.Instrucciones).HasColumnType("text").HasMaxLength(1000);
            b.Property(x => x.Completado).IsRequired();
            b.Property(x => x.FechaCompletado);

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.MaterialesAsignados)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Material)
             .WithMany(x => x.Asignaciones)
             .HasForeignKey(x => x.MaterialApoyoId)
             .OnDelete(DeleteBehavior.Cascade);

            // Evitar duplicado de asignación del mismo material al mismo paciente
            b.HasIndex(x => new { x.IdPaciente, x.MaterialApoyoId }).IsUnique();
        }
    }
    #endregion

    #region TareaPaciente
    public class TareaPacienteConfiguration : IEntityTypeConfiguration<TareaPaciente>
    {
        public void Configure(EntityTypeBuilder<TareaPaciente> b)
        {
            b.ToTable("TareasPaciente");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();

            b.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            b.Property(x => x.Descripcion).HasColumnType("text").HasMaxLength(2000);
            b.Property(x => x.FechaAsignacion).IsRequired();
            b.Property(x => x.FechaEntregaDeseada);
            b.Property(x => x.Completada).IsRequired();
            b.Property(x => x.FechaCompletada);
            b.Property(x => x.RespuestaTexto).HasColumnType("mediumtext").HasMaxLength(4000);
            b.Property(x => x.RespuestaArchivoUrl).HasMaxLength(800);

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.Tareas)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Sesion)
             .WithMany()
             .HasForeignKey(x => x.IdSesion)
             .OnDelete(DeleteBehavior.SetNull);
        }
    }
    #endregion

    #region Notificacion
    public class NotificacionConfiguration : IEntityTypeConfiguration<Notificacion>
    {
        public void Configure(EntityTypeBuilder<Notificacion> b)
        {
            b.ToTable("Notificaciones");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.Canal).HasConversion<int>().IsRequired();
            b.Property(x => x.Destino).HasMaxLength(256).IsRequired();
            b.Property(x => x.Mensaje).HasColumnType("text").HasMaxLength(1000).IsRequired();
            b.Property(x => x.ProgramadaPara).IsRequired();
            b.Property(x => x.Estado).HasConversion<int>().IsRequired();
            b.Property(x => x.Intentos).IsRequired();
            b.Property(x => x.ErrorUltimoIntento).HasColumnType("text").HasMaxLength(1000);

            b.HasIndex(x => new { x.Estado, x.ProgramadaPara });

            b.HasOne(x => x.Paciente)
             .WithMany(x => x.Notificaciones)
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasOne(x => x.Profesional)
             .WithMany()
             .HasForeignKey(x => x.IdProfesional)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasOne(x => x.Cita)
             .WithMany()
             .HasForeignKey(x => x.IdCita)
             .OnDelete(DeleteBehavior.SetNull);
        }
    }
    #endregion

    #region Pago
    public class PagoConfiguration : IEntityTypeConfiguration<Pago>
    {
        public void Configure(EntityTypeBuilder<Pago> b)
        {
            b.ToTable("Pagos");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdCita).IsRequired();

            b.Property(x => x.Monto).HasPrecision(12, 2).IsRequired();
            b.Property(x => x.Moneda).HasMaxLength(10).IsRequired();
            b.Property(x => x.Estado).HasConversion<int>().IsRequired();
            b.Property(x => x.Metodo).HasConversion<int>().IsRequired();
            b.Property(x => x.FechaPago).IsRequired();
            b.Property(x => x.ReferenciaTransaccion).HasMaxLength(120);
            b.Property(x => x.ComprobanteUrl).HasMaxLength(800);

            b.HasOne(x => x.Cita)
             .WithMany()
             .HasForeignKey(x => x.IdCita)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

    #region PermisoCompartidoRegistro
    public class PermisoCompartidoRegistroConfiguration : IEntityTypeConfiguration<PermisoCompartidoRegistro>
    {
        public void Configure(EntityTypeBuilder<PermisoCompartidoRegistro> b)
        {
            b.ToTable("PermisosCompartidos");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdPaciente).IsRequired();
            b.Property(x => x.IdProfesionalOwner).IsRequired();
            b.Property(x => x.IdProfesionalInvitado).IsRequired();

            b.Property(x => x.Permiso).HasConversion<int>().IsRequired();
            b.Property(x => x.FechaOtorgado).IsRequired();

            b.HasOne(x => x.Paciente)
             .WithMany()
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.ProfesionalOwner)
             .WithMany()
             .HasForeignKey(x => x.IdProfesionalOwner)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.ProfesionalInvitado)
             .WithMany()
             .HasForeignKey(x => x.IdProfesionalInvitado)
             .OnDelete(DeleteBehavior.Restrict);

            // Evita duplicación del mismo invitado sobre el mismo paciente
            b.HasIndex(x => new { x.IdPaciente, x.IdProfesionalInvitado }).IsUnique();
        }
    }
    #endregion

    #region SupervisionCaso
    public class SupervisionCasoConfiguration : IEntityTypeConfiguration<SupervisionCaso>
    {
        public void Configure(EntityTypeBuilder<SupervisionCaso> b)
        {
            b.ToTable("SupervisionesCaso");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdSupervisor).IsRequired();
            b.Property(x => x.IdTerapeuta).IsRequired();

            b.Property(x => x.Fecha).IsRequired();
            b.Property(x => x.Comentarios).HasColumnType("mediumtext").HasMaxLength(4000);

            b.HasOne(x => x.Supervisor)
             .WithMany()
             .HasForeignKey(x => x.IdSupervisor)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.Terapeuta)
             .WithMany()
             .HasForeignKey(x => x.IdTerapeuta)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.Paciente)
             .WithMany()
             .HasForeignKey(x => x.IdPaciente)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasOne(x => x.Sesion)
             .WithMany()
             .HasForeignKey(x => x.IdSesion)
             .OnDelete(DeleteBehavior.SetNull);
        }
    }
    #endregion

    #region AlertaRiesgo
    public class AlertaRiesgoConfiguration : IEntityTypeConfiguration<AlertaRiesgo>
    {
        public void Configure(EntityTypeBuilder<AlertaRiesgo> b)
        {
            b.ToTable("AlertasRiesgo");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.IdSesion).IsRequired();

            b.Property(x => x.Nivel).HasConversion<int>().IsRequired();
            b.Property(x => x.TextoDetectado).HasColumnType("text").HasMaxLength(2000).IsRequired();
            b.Property(x => x.DetectadoPorIA).IsRequired();
            b.Property(x => x.AccionTomada).HasColumnType("text").HasMaxLength(1000);

            b.HasOne(x => x.Sesion)
             .WithMany(x => x.Alertas)
             .HasForeignKey(x => x.IdSesion)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
    #endregion

}
