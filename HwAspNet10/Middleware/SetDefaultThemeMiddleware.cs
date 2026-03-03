using HwAspNet10.Constants;

namespace HwAspNet10.Middleware
{
    public class SetDefaultThemeMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;
        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Cookies.ContainsKey(CookieKeys.Theme))
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    Secure = true,
                    HttpOnly = true,
                };

                context.Response.Cookies.Append(CookieKeys.Theme, ThemeValues.Light, options);
            }

            await _next(context);
        }
    }

    public static class SetDefaultThemeMiddlewareExtensions
    {
        public static IApplicationBuilder UseDefaultTheme(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SetDefaultThemeMiddleware>();
        }
    }
}
