namespace AuthService.Presentation.Middlewares;

using AuthService.Presentation.Responses;
using System.Net;

public class ApiGatewayValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiGatewayValidationMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public ApiGatewayValidationMiddleware(
        RequestDelegate next,
        ILogger<ApiGatewayValidationMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.ToString();

        if (path.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase))
        {
            var clientIp = context.Connection.RemoteIpAddress?.ToString();
            var allowedIps = _configuration.GetSection("AllowedIPs").Get<List<string>>() ?? new List<string>();

            if (!IsIpAllowed(clientIp, allowedIps))
            {
                _logger.LogWarning($"❌ IP NO AUTORIZADA: {clientIp}");
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Acceso denegado: IP no autorizada", "FORBIDDEN")
                );
            }

            _logger.LogInformation($"✅ IP AUTORIZADA: {clientIp}");
        }

        await _next(context);
    }

    private static bool IsIpAllowed(string? clientIp, List<string> allowedIps)
    {
        if (string.IsNullOrWhiteSpace(clientIp)) return false;

        foreach (var allowedIp in allowedIps)
        {
            if (allowedIp == clientIp) return true;
            if (allowedIp.Contains("/") && IsInCidrRange(clientIp, allowedIp)) return true;
            if ((allowedIp == "localhost" || allowedIp == "127.0.0.1") && 
                (clientIp == "127.0.0.1" || clientIp == "::1")) return true;
        }

        return false;
    }

    private static bool IsInCidrRange(string ip, string cidr)
    {
        try
        {
            var parts = cidr.Split('/');
            var ipAddr = IPAddress.Parse(ip);
            var networkAddr = IPAddress.Parse(parts[0]);
            var maskLength = int.Parse(parts[1]);

            if (ipAddr.AddressFamily != networkAddr.AddressFamily) return false;

            var ipBytes = ipAddr.GetAddressBytes();
            var networkBytes = networkAddr.GetAddressBytes();
            var maskBytes = new byte[ipBytes.Length];

            var fullBytes = maskLength / 8;
            var remainingBits = maskLength % 8;

            for (int i = 0; i < fullBytes; i++) maskBytes[i] = 0xFF;
            if (remainingBits > 0) maskBytes[fullBytes] = (byte)(0xFF << (8 - remainingBits));

            for (int i = 0; i < ipBytes.Length; i++)
                if ((ipBytes[i] & maskBytes[i]) != (networkBytes[i] & maskBytes[i])) return false;

            return true;
        }
        catch { return false; }
    }
}