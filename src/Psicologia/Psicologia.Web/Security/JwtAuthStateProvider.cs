using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Psicologia.Web.Security
{
    public class JwtAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ITokenStore _store;
        private readonly JwtSecurityTokenHandler _handler = new();

        public JwtAuthStateProvider(ITokenStore store) => _store = store;

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var sess = await _store.GetAsync();
            if (sess is null || string.IsNullOrWhiteSpace(sess.Token))
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

            var principal = BuildPrincipal(sess.Token);
            return new AuthenticationState(principal);
        }

        // Nota: ya no llamamos a esto desde el componente después de login.
        public async Task SignInAsync(string token, DateTime expireAt)
        {
            await _store.SaveAsync(new AuthSession(token, expireAt));
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public async Task SignOutAsync()
        {
            await _store.ClearAsync();
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        private ClaimsPrincipal BuildPrincipal(string jwt)
        {
            var token = _handler.ReadJwtToken(jwt);
            var id = new ClaimsIdentity(token.Claims, authenticationType: "jwt");
            return new ClaimsPrincipal(id);
        }
    }
}
