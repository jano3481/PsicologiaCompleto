using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Psicologia.ApiService.Data;
using Psicologia.ApiService.Services;
using Psicologia.Domain.Entidades.Identity;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var cn = builder.Configuration.GetConnectionString("psicologia");

// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(cn, ServerVersion.AutoDetect(cn)));

builder.Services.AddHttpClient<OpenAiService>();
builder.Services.AddScoped<OpenAiService>();

builder.Services.AddControllers().AddJsonOptions(x =>
{
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// ===== JWT =====
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(n =>
    {
        // Lee clave con fallback
        var key = builder.Configuration["Jwt:Key"]
                  ?? builder.Configuration["llavejwt"]; // por si mantienes legacy

        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("JWT key no configurada. Define Jwt:Key o llavejwt.");

        var issuer = builder.Configuration["Jwt:Issuer"];
        var audience = builder.Configuration["Jwt:Audience"];

        n.TokenValidationParameters = new TokenValidationParameters
        {
            // Activa validaciones con los valores de appsettings
            ValidateIssuer = !string.IsNullOrWhiteSpace(issuer),
            ValidateAudience = !string.IsNullOrWhiteSpace(audience),
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.Zero
        };
    });

// Identity
builder.Services.AddIdentity<Usuario, Rol>(m =>
{
    m.Password.RequiredLength = 5;
    m.Password.RequireLowercase = true;
    m.Password.RequireUppercase = true;
    m.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
    m.Lockout.MaxFailedAccessAttempts = 3;
    m.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Psicologia.ApiService",
        Version = "v1"
    });

    // Auth en Swagger
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese: Bearer {token}"
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// (Opcional) CORS para probar desde front/Swagger si hace falta
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("open", p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Psicologia.ApiService v1");
});

// (Opcional) HTTPS si tu entorno lo usa
// app.UseHttpsRedirection();

app.UseCors("open");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
