using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Kit_Fitness_Api.Security
{
    public class JwtAuthenticationFilter : IAsyncActionFilter
    {
        private readonly JwtTokenProvider _tokenProvider;

        public JwtAuthenticationFilter(JwtTokenProvider tokenProvider)
        {
            _tokenProvider = tokenProvider;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Kiểm tra xem Action hoặc Controller có được gắn [AllowAnonymous] hay không
            bool hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em is AllowAnonymousAttribute);

            if (hasAllowAnonymous)
            {
                // Nếu có [AllowAnonymous] thì cho qua luôn, không kiểm tra token nữa
                await next();
                return;
            }

            var httpContext = context.HttpContext;

            if (!httpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var header = authHeader.ToString();
            if (!header.StartsWith("Bearer "))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var token = header.Substring("Bearer ".Length).Trim();
            var principal = _tokenProvider.ValidateToken(token);
            if (principal == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            httpContext.User = principal;
            await next();
        }
    }
}