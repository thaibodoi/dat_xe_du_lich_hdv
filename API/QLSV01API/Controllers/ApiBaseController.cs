using QLSV01API.Infrastructure;
using QLSV01API.Models;
using System.Net;
using System.Web.Http;

namespace QLSV01API.Controllers
{
    /// <summary>
    /// Lớp cơ sở giúp các Controller trả về chuẩn JSON ApiResponse thống nhất.
    /// </summary>
    public abstract class ApiBaseController : ApiController
    {
        protected TokenPayload CurrentUser
        {
            get
            {
                object obj;
                if (Request != null && Request.Properties.TryGetValue(RequireAuthAttribute.CurrentUserKey, out obj))
                {
                    return obj as TokenPayload;
                }
                return null;
            }
        }

        protected IHttpActionResult JsonOk<T>(T data, string message = "Thành công!", string detail = "")
        {
            return Ok(new ApiResponse<T>
            {
                Code = 200,
                Message = message,
                Detail = detail,
                Data = data
            });
        }

        protected IHttpActionResult JsonCreated<T>(T data, string message = "Tạo mới thành công!", string detail = "")
        {
            return Content(HttpStatusCode.Created, new ApiResponse<T>
            {
                Code = 201,
                Message = message,
                Detail = detail,
                Data = data
            });
        }

        protected IHttpActionResult JsonError(HttpStatusCode statusCode, string message, string detail = "")
        {
            return Content(statusCode, new ApiResponse<object>
            {
                Code = (int)statusCode,
                Message = message,
                Detail = detail,
                Data = null
            });
        }
    }
}
