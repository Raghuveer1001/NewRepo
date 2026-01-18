using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace VideoStreamingApp.API.Middleware
{
    public class JwtAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // TODO: Validate JWT from Authorization header
            await _next(context);
        }
    }
}
