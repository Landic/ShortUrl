using System.Net.Http.Headers;

namespace ShortUrl.RazorPages.Services
{
    public class ApiClient
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public ApiClient(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public HttpClient CreateClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5044")
            };

            var token = _contextAccessor.HttpContext?
                .User
                .FindFirst("access_token")?
                .Value;

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }
    }
}
