using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace QLSV01API.Infrastructure
{
    /// <summary>
    /// Cho phép các Client khác cổng/tên miền (Web Mobile, Tablet) gọi API qua CORS.
    /// </summary>
    public class CorsMessageHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Options)
            {
                var preflight = new HttpResponseMessage(HttpStatusCode.OK);
                AddCorsHeaders(preflight);
                return preflight;
            }

            var response = await base.SendAsync(request, cancellationToken);
            AddCorsHeaders(response);
            return response;
        }

        private static void AddCorsHeaders(HttpResponseMessage response)
        {
            if (response == null) return;
            response.Headers.Remove("Access-Control-Allow-Origin");
            response.Headers.Remove("Access-Control-Allow-Methods");
            response.Headers.Remove("Access-Control-Allow-Headers");

            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        }
    }
}
