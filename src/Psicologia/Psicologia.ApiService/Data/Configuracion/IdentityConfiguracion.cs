using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Psicologia.Domain.Entidades.Identity;
using Psicologia.Domain.Tipos;

namespace Psicologia.ApiService.Data.Configuracion
{
    public sealed class IdentityRoleConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> e)
        {
            e.ToTable("Roles");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.Name).HasMaxLength(Longitudes.Descripcion).HasColumnName("Nombre");
            e.Property(m => m.NormalizedName).HasMaxLength(Longitudes.Descripcion).HasColumnName("NombreNormalizado");
            e.Property(m => m.ConcurrencyStamp).HasMaxLength(Longitudes.Key).HasColumnName("HashConcurrencia");
            e.Property(m => m.Descripcion).HasMaxLength(Longitudes.Descripcion);

            e.HasIndex(m => m.NormalizedName).IsUnique().HasDatabaseName("RoleNameIndex").HasFilter("[NombreNormalizado] IS NOT NULL");

            e.HasData(
                new Rol
                {
                    Id = (int)Roles.Admin,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "eafb106c-3367-44ef-8283-dbbe2e3140f8", // FIJO
                    Descripcion = "Rol de administrador del sistema"
                },
                new Rol
                {
                    Id = (int)Roles.Cliente,
                    Name = "Cliente",
                    NormalizedName = "CLIENTE",
                    ConcurrencyStamp = "04f7fb7c-0efe-4c6e-b6bb-c28ae95fc815", // FIJO
                    Descripcion = "Rol de cliente del sistema"
                }
            ); 

        }
    }
    public sealed class IdentityUserConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> e)
        {
            e.ToTable("Usuarios");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.UserName).HasMaxLength(Longitudes.Identificacion).HasColumnName("Usuario").IsRequired();
            e.Property(m => m.NormalizedUserName).HasMaxLength(Longitudes.Identificacion).HasColumnName("UsuarioNormalizado");
            e.Property(m => m.Email).HasMaxLength(Longitudes.Correo).HasColumnName("Correo").IsRequired();
            e.Property(m => m.NormalizedEmail).HasMaxLength(Longitudes.Correo).HasColumnName("CorreoNormalizado");
            e.Property(m => m.EmailConfirmed).HasColumnName("CorreoConfirmado");
            //e.Property(m => m.PhoneNumber).HasMaxLength(Longitudes.Telefono).HasColumnName("Telefono");
            e.Property(m => m.PasswordHash).HasMaxLength(Longitudes.Key).HasColumnName("Clave").IsRequired();
            e.Property(m => m.UsuarioCreacion).HasMaxLength(Longitudes.Nombre).HasColumnName("UsuarioCreacion");

            e.Property(m => m.AccessFailedCount).HasColumnName("FallasInicio");
            e.Property(m => m.ConcurrencyStamp).HasMaxLength(Longitudes.Key).HasColumnName("HashConcurrencia");
            e.Property(m => m.LockoutEnabled).HasColumnName("BloqueoHabilitado");
            e.Property(m => m.LockoutEnd).HasColumnName("BloqueoFechaFin");
            e.Property(m => m.PhoneNumberConfirmed).HasColumnName("TelefonoConfirmado");
            e.Property(m => m.SecurityStamp).HasMaxLength(Longitudes.Key).HasColumnName("HashSeguridad");
            e.Property(m => m.TwoFactorEnabled).HasColumnName("A2FHabilitado");

            e.Property(m => m.NombreCompleto).HasMaxLength(Longitudes.Descripcion).IsRequired();
            e.Property(m => m.Identificacion).HasMaxLength(Longitudes.Identificacion).IsRequired();
            e.Property(m => m.TelefonoMovil).HasMaxLength(Longitudes.Telefono);
            e.Property(m => m.Direccion).HasMaxLength(Longitudes.Direccion);

            e.HasIndex(m => m.Id).IsUnique();
            e.HasIndex(m => m.UserName).HasDatabaseName("UserNameIndex1").IsUnique();
            e.HasIndex(m => m.NormalizedEmail).HasDatabaseName("EmailIndex1");
            e.HasIndex(m => m.NormalizedUserName).IsUnique().HasDatabaseName("UserNameNormalizedIndex1").HasFilter("[UsuarioNormalizado] IS NOT NULL");

            e.HasMany(m => m.ReclamosUsuario).WithOne(m => m.Usuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(m => m.AccesosUsuario).WithOne(m => m.Usuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(m => m.UsuariosRoles).WithOne(m => m.Usuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(m => m.TokensUsuario).WithOne(m => m.Usuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);

            #region Seed Data
            e.HasData(new[] {
                //Usuario Mantenimiento
                new Usuario()
                {
                    Id = 1,
                    Identificacion = "1724164643001",
                    UserName = "Admin",
                    NormalizedUserName = "ADMIN",
                    NombreCompleto = "ADMINISTRADOR SISTEMA",
                    Email = "admin@hotmail.com",
                    NormalizedEmail = "ADMIN@HOTMAIL.COM",
                    ConcurrencyStamp = "82c846cd-46b3-4f51-86d9-62121659c516",
                    SecurityStamp = "2fa6728d-f291-43be-944b-8f7385ebe115",
                    PasswordHash = "AQAAAAIAAYagAAAAEAUf56Rd8m809J9ll4NJGrm01DW3UXAM8+sB2cl4ngsoOrY2z/vY9nSgwxkwvkcZzg==",
                    EmailConfirmed = true,
                    LockoutEnabled = false,
                    UsuarioCreacion = 1,
                    FechaCreacion = new DateTime(2023, 3, 2, 0, 0, 0, 0, DateTimeKind.Local).AddTicks(8033),
                    Direccion = "Pomasqui",
                    Estado = Estado.Activo,
                }
            });
            #endregion Seed Data

        }
    }

    public sealed class IdentityUserClaimConfiguration : IEntityTypeConfiguration<UsuarioReclamo>
    {
        public void Configure(EntityTypeBuilder<UsuarioReclamo> e)
        {
            e.ToTable("UsuariosReclamos");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.UserId).HasColumnName("IdUsuario");
            e.Property(m => m.ClaimType).HasMaxLength(Longitudes.Key).HasColumnName("Tipo");
            e.Property(m => m.ClaimValue).HasMaxLength(Longitudes.Key).HasColumnName("Valor");

            e.HasOne(m => m.Usuario).WithMany(m => m.ReclamosUsuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);

        }
    }

    public sealed class IdentityUserRoleConfiguration : IEntityTypeConfiguration<UsuarioRol>
    {
        public void Configure(EntityTypeBuilder<UsuarioRol> e)
        {
            e.ToTable("UsuariosRoles");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.RoleId).HasColumnName("IdRol");
            e.Property(m => m.UserId).HasColumnName("IdUsuario");

            e.HasOne(m => m.Usuario).WithMany(m => m.UsuariosRoles).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Rol).WithMany(m => m.UsuariosRoles).HasForeignKey(m => m.RoleId).OnDelete(DeleteBehavior.Restrict);


            // ========= SEED =========
            e.HasData(
                new UsuarioRol
                {
                    Id = 1,                 // PK autoincremental, pero en seed debes darle un valor único
                    UserId = 1,             // Usuario con Id = 1
                    RoleId = (int)Roles.Admin
                },
                new UsuarioRol
                {
                    Id = 2,                 // Otro registro
                    UserId = 1,             // El mismo usuario
                    RoleId = (int)Roles.Cliente
                }
            );

        }
    }

    public sealed class IdentityUserLoginConfiguration : IEntityTypeConfiguration<UsuarioAcceso>
    {
        public void Configure(EntityTypeBuilder<UsuarioAcceso> e)
        {
            e.ToTable("UsuariosAccesos");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.UserId).HasColumnName("IdUsuario");
            e.Property(m => m.LoginProvider).HasMaxLength(Longitudes.Key).HasColumnName("Proveedor");
            e.Property(m => m.ProviderDisplayName).HasMaxLength(Longitudes.Key).HasColumnName("ProveedorNombre");
            e.Property(m => m.ProviderKey).HasMaxLength(Longitudes.Key).HasColumnName("ProveedorClave");

            e.HasOne(m => m.Usuario).WithMany(m => m.AccesosUsuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class IdentityRoleClaimConfiguration : IEntityTypeConfiguration<RolReclamo>
    {
        public void Configure(EntityTypeBuilder<RolReclamo> e)
        {
            e.ToTable("RolesReclamos");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.RoleId).HasColumnName("IdRol");
            e.Property(m => m.ClaimType).HasMaxLength(Longitudes.Key).HasColumnName("Tipo");
            e.Property(m => m.ClaimValue).HasMaxLength(Longitudes.Key).HasColumnName("Valor");

            e.HasOne(m => m.Rol).WithMany(m => m.ReclamosRol).HasForeignKey(m => m.RoleId).OnDelete(DeleteBehavior.Restrict);

        }
    }

    public sealed class IdentityUserTokenConfiguration : IEntityTypeConfiguration<UsuarioToken>
    {
        public void Configure(EntityTypeBuilder<UsuarioToken> e)
        {
            e.ToTable("UsuariosTokens");
            e.Property(m => m.Id).ValueGeneratedOnAdd();
            e.Property(m => m.UserId).HasColumnName("IdUsuario");
            e.Property(m => m.LoginProvider).HasMaxLength(Longitudes.Key).HasColumnName("Proveedor");
            e.Property(m => m.Name).HasMaxLength(Longitudes.Key).HasColumnName("Nombre");
            e.Property(m => m.Value).HasMaxLength(Longitudes.Key).HasColumnName("Valor");

            e.HasOne(m => m.Usuario).WithMany(m => m.TokensUsuario).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
