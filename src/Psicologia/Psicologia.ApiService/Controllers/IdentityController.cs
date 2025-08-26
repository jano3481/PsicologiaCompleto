using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Psicologia.ApiService.Data;
using Psicologia.Domain.Entidades.Identity;
using Psicologia.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Psicologia.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IdentityController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly RoleManager<Rol> _roleManager;
        private readonly IConfiguration _config;

        public IdentityController(
            AppDbContext db,
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            RoleManager<Rol> roleManager,
            IConfiguration config)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _config = config;
        }

        // Ping para probar (evita ambigüedad con Login POST)
        [HttpGet("ping")]
        [AllowAnonymous]
        public IActionResult Ping() => Ok("OK");

        // ========= REGISTRO =========
        [HttpPost("registrar")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaAutenticacion>> Registrar([FromBody] RegistroUsuarioDTO modelo)
        {
            try
            {
                if (modelo == null) return BadRequest("Modelo nulo.");
                if (string.IsNullOrWhiteSpace(modelo.Email) || string.IsNullOrWhiteSpace(modelo.Usuario))
                    return BadRequest("Usuario y Email son requeridos.");
                if (string.IsNullOrWhiteSpace(modelo.PasswordHash))
                    return BadRequest("La contraseña es requerida.");

                // Validaciones de unicidad
                var existeUserName = await _userManager.Users.AnyAsync(u => u.UserName == modelo.Usuario);
                if (existeUserName) return BadRequest("El nombre de usuario ya existe.");

                var existeEmail = await _userManager.Users.AnyAsync(u => u.Email == modelo.Email);
                if (existeEmail) return BadRequest("El correo ya está en uso.");

                var usuario = new Usuario
                {
                    UserName = modelo.Usuario,
                    Email = modelo.Email,
                    NombreCompleto = modelo.NombreCompleto,
                    Identificacion = modelo.Identificacion,
                    Direccion = modelo.Direccion,
                    TelefonoMovil = modelo.TelefonoMovil,
                    EmailConfirmed = true, // ajusta según tu flujo
                    UsuarioCreacion = modelo.UsuarioCreacion,
                    NormalizedEmail = modelo.Email.ToUpper(),
                    LockoutEnabled = true,
                    LockoutEnd = null,
                    AccessFailedCount = 0,
                    FechaCreacion = DateTime.Now,
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    FechaModificacion = null,
                    NormalizedUserName = modelo.Usuario.ToUpper(),
                    PhoneNumber = modelo.TelefonoMovil,
                    PhoneNumberConfirmed = true,
                };

                // IMPORTANTE: PasswordHash en tu DTO parece contener la contraseña en texto plano;
                // aquí DEBE pasarse como 'password' al CreateAsync (Identity lo hashea internamente)
                var crearResult = await _userManager.CreateAsync(usuario, modelo.PasswordHash);
                if (!crearResult.Succeeded)
                    return BadRequest(string.Join(" | ", crearResult.Errors.Select(e => $"{e.Code}: {e.Description}")));

                // Asignación de rol por Id (si envían IdRol)
                if (modelo.IdRol > 0)
                {
                    var rol = await _roleManager.FindByIdAsync(modelo.IdRol.ToString());
                    if (rol == null) return BadRequest("El rol indicado no existe.");
                    var addRole = await _userManager.AddToRoleAsync(usuario, rol.Name!);
                    if (!addRole.Succeeded)
                        return BadRequest(string.Join(" | ", addRole.Errors.Select(e => $"{e.Code}: {e.Description}")));
                }

                // Devolver JWT
                var token = await ConstruirTokenPorUsuario(usuario);
                return Ok(token);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // ========= LOGIN =========
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaAutenticacion>> Login([FromBody] LoginUsuarioDTO model)
        {
            if (model == null) return BadRequest("Modelo nulo.");

            // Puedes permitir login por usuario o email (aquí por UserName)
            var user = await _userManager.FindByNameAsync(model.Usuario);
            if (user == null)
                return Unauthorized(new RespuestaAutenticacion { Error = true, Mensaje = "Credenciales inválidas." });

            // Si tienes un enum de estado en Usuario, valida aquí (ej. EstadosUsuarios.Activo)
            // if (user.Estado != EstadosUsuarios.Activo) return Unauthorized(...);

            var signIn = await _signInManager.CheckPasswordSignInAsync(user, model.Clave, lockoutOnFailure: true);
            if (!signIn.Succeeded)
                return Unauthorized(new RespuestaAutenticacion { Error = true, Mensaje = "Credenciales inválidas." });

            var token = await ConstruirTokenPorUsuario(user);
            return Ok(token);
        }

        // ========= RENOVAR TOKEN =========
        [HttpGet("renovar-token")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<RespuestaAutenticacion>> RenovarToken()
        {
            // Tomamos el Email del claim estándar
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new RespuestaAutenticacion { Error = true, Mensaje = "Token sin email." });

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Unauthorized(new RespuestaAutenticacion { Error = true, Mensaje = "Usuario no encontrado." });

            var token = await ConstruirTokenPorUsuario(user);
            return Ok(token);
        }

        // ========= OBTENER USUARIO POR ID =========
        [HttpGet("usuario/{id:int}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<Usuario>> GetUsuarioById([FromRoute] int id)
        {
            var usuario = await _db.Usuarios
                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        // ========= PERFIL (yo) =========
        [HttpGet("me")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<object>> Me()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idStr, out var id)) return Unauthorized();

            var user = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.NombreCompleto,
                Roles = roles
            });
        }

        // ========= CONSTRUCCIÓN JWT =========
        private async Task<RespuestaAutenticacion> ConstruirTokenPorUsuario(Usuario usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, usuario.Email ?? string.Empty),
                new Claim(ClaimTypes.GivenName, usuario.NombreCompleto ?? string.Empty),
                new Claim("IdUsuario", usuario.Id.ToString())
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            // Lee la key desde appsettings. Acepta "Jwt:Key" o el legacy "llavejwt"
            var keyStr = _config["Jwt:Key"] ?? _config["llavejwt"];
            if (string.IsNullOrWhiteSpace(keyStr))
                throw new InvalidOperationException("Config JWT no encontrada. Defina Jwt:Key o llavejwt.");

            var issuer = _config["Jwt:Issuer"];   // opcional
            var audience = _config["Jwt:Audience"]; // opcional

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expireMinutes = 60 * 24 * 365; // 1 año por defecto
            if (int.TryParse(_config["Jwt:ExpireMinutes"], out var cfgMinutes) && cfgMinutes > 0)
                expireMinutes = cfgMinutes;

            var expiracion = DateTime.UtcNow.AddMinutes(expireMinutes);

            var token = new JwtSecurityToken(
                issuer: string.IsNullOrWhiteSpace(issuer) ? null : issuer,
                audience: string.IsNullOrWhiteSpace(audience) ? null : audience,
                claims: claims,
                expires: expiracion,
                signingCredentials: creds);

            return new RespuestaAutenticacion
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiracion = expiracion,
                Error = false,
                Mensaje = "OK"
            };
        }
    }
}
