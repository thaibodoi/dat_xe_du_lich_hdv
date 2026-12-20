using ViVu.Api.Infrastructure;
using System.Web.Http;

namespace ViVu.Api
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Bật CORS cho phép Client Mobile / Tablet (HTML/JS) gọi chéo cổng
            config.MessageHandlers.Add(new CorsMessageHandler());

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
