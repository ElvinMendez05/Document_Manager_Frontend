using System.Net;
using System.Net.Http.Headers;

namespace Document_Manager_Frontend.Services.ApiClient
{
    public class ApiClient
    {
        private readonly IHttpClientFactory _factory;
        private readonly IHttpContextAccessor _contextAccessor;

        public ApiClient(
            IHttpClientFactory factory,
            IHttpContextAccessor contextAccessor)
        {
            _factory = factory;
            _contextAccessor = contextAccessor;
        }

        private HttpClient CreateClient()
        {
            var client = _factory.CreateClient("ApiClient");

            var token = _contextAccessor.HttpContext?
                .Session.GetString("JWToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        private async Task<HttpResponseMessage> HandleResponse(
            HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var context = _contextAccessor.HttpContext;

                if (context != null)
                {
                    context.Session.Remove("JWToken");
                    context.Response.Redirect("/auth/login");
                }
            }

            return response;
        }

        // ---------- JSON ----------

        public async Task<HttpResponseMessage> PostAsync(
            string url,
            object data)
        {
             var client = CreateClient();
            var  response = await client.PostAsJsonAsync(url, data);
            return await HandleResponse(response);
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            var client = CreateClient();
            var response = await client.GetAsync(url);
            return await HandleResponse(response);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            var client = CreateClient();
            var response = await client.DeleteAsync(url);
            return await HandleResponse(response);
        }

        // ---------- MULTIPART (UPLOAD) ----------

        public async Task<HttpResponseMessage> PostMultipartAsync(
            string url,
            MultipartFormDataContent content)
        {
            {
            var client = CreateClient();
            var response = await client.PostAsync(url, content);
            return await HandleResponse(response);

            }
        }
    }
}
