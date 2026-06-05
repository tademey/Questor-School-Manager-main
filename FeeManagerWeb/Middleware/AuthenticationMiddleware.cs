using System.Net;

namespace FeeManagerWeb.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            // Do not attempt to rewrite body once response has started.
            if (context.Response.HasStarted)
            {
                _logger.LogDebug("Skipping auth response rewrite because response already started for {Path}", context.Request.Path);
                return;
            }

            // Handle authentication and authorization responses
            if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
            {
                _logger.LogWarning("Unauthorized access attempt to {Path} by {User}", 
                    context.Request.Path, 
                    context.User?.Identity?.Name ?? "Anonymous");

                // For API requests, return JSON
                if (IsApiRequest(context))
                {
                    context.Response.Clear();
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
                    {
                        error = "Unauthorized",
                        message = "Authentication required to access this resource",
                        statusCode = 401
                    }));
                }
                // For web requests, redirect to login will be handled by cookie configuration
            }
            else if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
            {
                _logger.LogWarning("Forbidden access attempt to {Path} by {User}", 
                    context.Request.Path, 
                    context.User?.Identity?.Name ?? "Anonymous");

                // For API requests, return JSON
                if (IsApiRequest(context))
                {
                    context.Response.Clear();
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
                    {
                        error = "Forbidden",
                        message = "You don't have permission to access this resource",
                        statusCode = 403
                    }));
                }
                // For web requests, redirect to access denied will be handled by status code pages
            }
        }

        private static bool IsApiRequest(HttpContext context)
        {
            return context.Request.Path.StartsWithSegments("/api") ||
                   context.Request.Headers.Accept.Any(h => h?.Contains("application/json") == true) ||
                   context.Request.ContentType?.Contains("application/json") == true;
        }
    }
}
