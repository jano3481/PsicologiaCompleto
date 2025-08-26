using System.Net.Http.Headers;

namespace Psicologia.Web.Security
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly ITokenStore _store;
        public AuthHeaderHandler(ITokenStore store) => _store = store;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var sess = await _store.GetAsync();
            if (sess is not null && !string.IsNullOrWhiteSpace(sess.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", sess.Token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }

}
