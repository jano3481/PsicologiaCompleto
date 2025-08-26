using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Text.Json;

namespace Psicologia.Web.Security
{
    public interface ITokenStore
    {
        Task SaveAsync(AuthSession session);
        Task<AuthSession?> GetAsync();
        Task ClearAsync();
    }

    public record AuthSession(string Token, DateTime ExpireAt);

    public class ServerSessionTokenStore : ITokenStore
    {
        private readonly IHttpContextAccessor _http;
        private const string SessionKey = "auth.session";

        public ServerSessionTokenStore(IHttpContextAccessor http) => _http = http;

        public Task SaveAsync(AuthSession session)
        {
            var ctx = _http.HttpContext ?? throw new InvalidOperationException("No HttpContext");
            var json = JsonSerializer.Serialize(session);
            ctx.Session.SetString(SessionKey, json);
            return Task.CompletedTask;
        }

        public Task<AuthSession?> GetAsync()
        {
            var ctx = _http.HttpContext;
            if (ctx is null) return Task.FromResult<AuthSession?>(null);

            var json = ctx.Session.GetString(SessionKey);
            if (string.IsNullOrWhiteSpace(json)) return Task.FromResult<AuthSession?>(null);

            var sess = JsonSerializer.Deserialize<AuthSession>(json);
            if (sess is null) return Task.FromResult<AuthSession?>(null);

            // expirar de forma proactiva
            if (sess.ExpireAt <= DateTime.UtcNow)
            {
                ctx.Session.Remove(SessionKey);
                return Task.FromResult<AuthSession?>(null);
            }

            return Task.FromResult<AuthSession?>(sess);
        }

        public Task ClearAsync()
        {
            _http.HttpContext?.Session.Remove(SessionKey);
            return Task.CompletedTask;
        }
    }

}
