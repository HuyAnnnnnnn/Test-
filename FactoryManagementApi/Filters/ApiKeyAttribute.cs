using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Threading.Tasks;

namespace FactoryManagementApi.Filters
{
    // Thẻ này cho phép bạn dùng nhãn [ApiKey] trên đầu Class hoặc Method
    [AttributeUsage(validOn: AttributeTargets.Method | AttributeTargets.Class)]
    public class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        private const string ApiKeyHeaderName = "X-API-KEY";
        private const string TargetApiKey = "FactorySecretKey123"; // Mã mật khẩu bí mật của nhà máy

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // 1. Kiểm tra xem súng quét/thiết bị có gửi kèm header X-API-KEY hay không
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                // Nếu không có, chặn đứng tại cổng và trả về lỗi 401 Unauthorized kèm lời nhắn
                context.Result = new ObjectResult(new { message = "Lỗi bảo mật: Không tìm thấy khóa xác thực X-API-KEY ở Header!" })
                {
                    StatusCode = 401
                };
                return; // Chặn đứng luồng chạy, không cho vào Controller
            }

            // 2. Nếu có gửi kèm, đối chiếu xem mã mật khẩu có khớp với hệ thống không
            if (!TargetApiKey.Equals(extractedApiKey))
            {
                // Nếu sai mật khẩu, chặn đứng và trả về lỗi 403 Forbidden
                context.Result = new ObjectResult(new { message = "Lỗi bảo mật: Khóa xác thực X-API-KEY không chính xác!" })
                {
                    StatusCode = 403
                };
                return; // Chặn đứng luồng chạy
            }

            // 3. Nếu đúng mật khẩu, bảo vệ mở cổng cho luồng chạy tiếp tục đi thẳng vào Controller
            await next();
        }
    }
}
