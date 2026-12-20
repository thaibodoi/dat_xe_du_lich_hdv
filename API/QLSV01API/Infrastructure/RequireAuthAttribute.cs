using QLSV01API.Models;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace QLSV01API.Infrastructure
{
    /// <summary>
    /// Filter kiểm tra Token đăng nhập (và phân quyền VaiTro nếu có) trên các API cần bảo vệ.
    /// </summary>
    public class RequireAuthAttribute : AuthorizationFilterAttribute
    {
        public const string CurrentUserKey = "CurrentUser";

        public string Role { get; set; }

        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var authHeader = actionContext.Request.Headers.Authorization;
            if (authHeader == null ||
                !string.Equals(authHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                actionContext.Response = BuildUnauthorized(actionContext, "Bạn chưa đăng nhập hoặc thiếu Token!");
                return;
            }

            var payload = TokenHelper.ValidateToken(authHeader.Parameter.Trim());
            if (payload == null)
            {
                actionContext.Response = BuildUnauthorized(actionContext, "Token không hợp lệ hoặc đã hết hạn!");
                return;
            }

            if (!string.IsNullOrEmpty(Role) &&
                !string.Equals(payload.VaiTro, Role, StringComparison.OrdinalIgnoreCase))
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Unauthorized,
                    new ApiResponse<object>
                    {
                        Code = 401,
                        Message = "Bạn không có quyền thực hiện chức năng này!",
                        Detail = "Yêu cầu vai trò: " + Role,
                        Data = null
                    });
                return;
            }

            actionContext.Request.Properties[CurrentUserKey] = payload;
        }

        private static HttpResponseMessage BuildUnauthorized(HttpActionContext context, string detail)
        {
            return context.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                new ApiResponse<object>
                {
                    Code = 401,
                    Message = "Xác thực thất bại!",
                    Detail = detail,
                    Data = null
                });
        }
    }
}
