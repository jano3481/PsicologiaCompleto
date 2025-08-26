using Microsoft.AspNetCore.Components.Authorization;
using Psicologia.Web.Components;
using Psicologia.Web.Security;
using Psicologia.Web.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ===== Aspire defaults (si usas Aspire, déjalo) =====
builder.AddServiceDefaults();

// ===== Razor Components (Blazor Web App) =====
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); // Usaremos @rendermode InteractiveServer

// ===== Caching / Antiforgery / Sesión =====
builder.Services.AddOutputCache();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.Cookie.Name = "psicologia.session";
    o.IdleTimeout = TimeSpan.FromHours(8);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

builder.Services.AddAntiforgery();
builder.Services.AddHttpContextAccessor();

// ===== Autorización en cliente (no esquema de auth del servidor) =====
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// ===== Almacenamiento de token en sesión =====
builder.Services.AddScoped<ITokenStore, ServerSessionTokenStore>();

// ===== DelegatingHandler para Authorization header =====
builder.Services.AddTransient<AuthHeaderHandler>();

// ===== HttpClient hacia tu ApiService (vía Aspire) =====
builder.Services.AddHttpClient("ApiService", client =>
{
    // En Aspire, "https+http://{service}" es válido. Ajusta si no usas Aspire.
    client.BaseAddress = new Uri("https+http://apiservice");
})
.AddHttpMessageHandler<AuthHeaderHandler>();

// ===== BaseApiService (usa HttpClient nombrado) =====
builder.Services.AddScoped<BaseApiService>(sp =>
{
    var f = sp.GetRequiredService<IHttpClientFactory>();
    return new BaseApiService(f.CreateClient("ApiService"));
});

// ===== Servicios de autenticación (cliente) =====
builder.Services.AddScoped<AuthService>(sp =>
{
    var f = sp.GetRequiredService<IHttpClientFactory>();
    return new AuthService(f.CreateClient("ApiService"));
});

builder.Services.AddScoped<JwtAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());

// ======== Servicios de dominio (consumen TODAS las APIs) ========
builder.Services.AddScoped<ICatalogosService, CatalogosService>();
builder.Services.AddScoped<IProfesionalesService, ProfesionalesService>();
builder.Services.AddScoped<IPacientesService, PacientesService>();
builder.Services.AddScoped<ICitasService, CitasService>();
builder.Services.AddScoped<ISesionesService, SesionesService>();
builder.Services.AddScoped<INotasSesionService, NotasSesionService>();
builder.Services.AddScoped<IMaterialesService, MaterialesService>();
builder.Services.AddScoped<IAsignacionesMaterialService, AsignacionesMaterialService>();
builder.Services.AddScoped<ITareasPacienteService, TareasPacienteService>();
builder.Services.AddScoped<IAdjuntosService, AdjuntosService>();
builder.Services.AddScoped<INotificacionesService, NotificacionesService>();
builder.Services.AddScoped<IPagosService, PagosService>();
builder.Services.AddScoped<IPermisosService, PermisosService>();
builder.Services.AddScoped<ISupervisionesService, SupervisionesService>();
builder.Services.AddScoped<IAlertasRiesgoService, AlertasRiesgoService>();
builder.Services.AddScoped<IIAService, IAService>();
builder.Services.AddScoped<IDashboardsService, DashboardsService>();

var app = builder.Build();

// ===== Pipeline =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();      // por si sirves estáticos
app.MapStaticAssets();     // requerido por WebApp moderna

app.UseAntiforgery();
app.UseSession();          // 👈 habilita sesión (TokenStore)
app.UseOutputCache();

// ===== Endpoints auxiliares para login/logout (guardan en sesión) =====
// Variante GET (simple y sin JS). En producción, prefiera POST.
app.MapGet("/auth/signin", async (HttpContext http, ITokenStore store) =>
{
    var token = http.Request.Query["token"].ToString();
    var expRaw = http.Request.Query["exp"].ToString();

    if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(expRaw))
        return Results.BadRequest("Missing token/exp");

    if (!DateTime.TryParse(expRaw, out var exp))
        return Results.BadRequest("Bad exp format");

    await store.SaveAsync(new AuthSession(token, exp));
    return Results.Redirect("/"); // vuelve al home autenticado
});

// (Opcional) endpoint de signout por GET (evita escribir sesión desde evento interactivo)
app.MapGet("/auth/signout", async (ITokenStore store) =>
{
    await store.ClearAsync();
    return Results.Redirect("/login");
});

// ===== Razor Components endpoints =====
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode(); // habilita InteractiveServer

// Aspire “health” & default
app.MapDefaultEndpoints();

app.Run();
