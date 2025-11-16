using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace ApiGateway.Middleware
{
    public class AuthCookieMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthCookieMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1) For all requests: if we have an accessToken cookie but no Authorization header,
            //    add Authorization: Bearer <token> so JwtBearer can authenticate it.
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                if (context.Request.Cookies.TryGetValue("accessToken", out var accessToken) &&
                    !string.IsNullOrWhiteSpace(accessToken))
                {
                    context.Request.Headers["Authorization"] = $"Bearer {accessToken}";
                }
            }

            // 2) For /auth/refresh-token without a JSON body, build it from cookies so that
            //    the AuthService can read the tokens from the request body as expected.
            if (context.Request.Path.HasValue &&
                context.Request.Path.Value!.Contains("/auth/refresh-token", StringComparison.OrdinalIgnoreCase))
            {
                if (context.Request.ContentLength == null || context.Request.ContentLength == 0)
                {
                    var access = context.Request.Cookies["accessToken"];
                    var refresh = context.Request.Cookies["refreshToken"];

                    if (!string.IsNullOrEmpty(access) || !string.IsNullOrEmpty(refresh))
                    {
                        var payload = JsonSerializer.Serialize(new
                        {
                            AccessToken = access ?? string.Empty,
                            RefreshToken = refresh ?? string.Empty
                        });

                        var bytes = Encoding.UTF8.GetBytes(payload);
                        context.Request.Body = new MemoryStream(bytes);
                        context.Request.ContentLength = bytes.Length;
                        context.Request.ContentType = "application/json";
                    }
                }
            }

            await _next(context);
        }
    }

    public static class AuthCookieMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthCookieMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthCookieMiddleware>();
        }
    }
}
