using AuthService.Presentation.Responses;

namespace AuthService.Presentation.Middlewares;

public class OriginValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<OriginValidationMiddleware> _logger;
    private readonly List<string> _allowedOrigins;

    public OriginValidationMiddleware(
        RequestDelegate next,
        ILogger<OriginValidationMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _allowedOrigins = new List<string>();
        
        var apiGatewayOrigin = configuration["AllowedOrigins:ApiGateway"];
        if (!string.IsNullOrEmpty(apiGatewayOrigin))
        {
            _allowedOrigins.Add(apiGatewayOrigin);
        }
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.ToString();

        if (path.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase))
        {
            var origin = context.Request.Headers["Origin"].ToString();

            _logger.LogInformation(
                $"📍 Origin validation para {path}\n" +
                $"   Origin header: {(string.IsNullOrEmpty(origin) ? "[NO PRESENTE]" : origin)}");

            if (!string.IsNullOrEmpty(origin) && !IsOriginAllowed(origin))
            {
                _logger.LogWarning($"❌ ORIGIN NO AUTORIZADO: {origin}");
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Acceso denegado: origen no autorizado", "FORBIDDEN")
                );
                return;
            }
        }

        await _next(context);
    }

    private bool IsOriginAllowed(string origin)
    {
        return _allowedOrigins.Any(allowed => 
            origin.Equals(allowed, StringComparison.OrdinalIgnoreCase));
    }
}