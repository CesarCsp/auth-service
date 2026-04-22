using AuthService.Application.Exceptions;
using AuthService.Presentation.Responses;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = Guid.NewGuid().ToString();

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex, traceId);
        }
    }

    private async Task HandleException(HttpContext context, Exception ex, string traceId)
    {
        var statusCode = 500;
        var errorCode = "INTERNAL_ERROR";
        var message = "Error interno del servidor";

        // 🔎 MAPEO DE EXCEPCIONES
        switch (ex)
        {
            case ValidationException e:
                statusCode = 400;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;

            case AuthenticationException e:
                statusCode = 401;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;

            case AuthorizationException e:
                statusCode = 403;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;

            case NotFoundException e:
                statusCode = 404;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;

            case ConflictException e:
                statusCode = 409;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;

            case ExternalServiceException e:
                statusCode = 503;
                errorCode = e.ErrorCode;
                message = e.Message;
                break;
        }
   
        // 🧾 LOG ESTRUCTURADO
        var errorLog = new
        {
            TraceId = traceId,
            Service = "AuthService",
            Timestamp = DateTime.UtcNow,
            Path = context.Request.Path,
            Method = context.Request.Method,
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Message = message,
            TechnicalMessage = ex.Message,
           
            Source = ex.Source,
            InnerException = SanitizeInnerException(ex.InnerException),
             InnerExceptionType = ex.InnerException?.GetType().Name,

            ExternalErrorCategory = GetExternalErrorType(ex)
        };

        // 🔥 AQUÍ decides qué guardar en DB (por ahora log)
        if (ex is ExternalServiceException || statusCode == 500)
        {
            _logger.LogError(ex, "🔥 ERROR CRÍTICO QUE SE TIENE QUE GUARDAR {@errorLog}. Info adicional: {extra}", errorLog, "🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍🔍ALSKDNALDN");

            // 👉 FUTURO:
            // await _errorRepository.SaveAsync(errorLog);
        }
        else
        {
            _logger.LogWarning("⚠️ ERROR CONTROLADO {@errorLog}", errorLog);
        }

        // 📤 RESPONSE
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message, errorCode);

        await context.Response.WriteAsJsonAsync(response);

    }
    private string GetExternalErrorType(Exception ex)
    {
        var msg = ex.InnerException?.Message ?? "";

        if (msg.Contains("timeout", StringComparison.OrdinalIgnoreCase))
            return "TIMEOUT";

        if (msg.Contains("connect", StringComparison.OrdinalIgnoreCase))
            return "CONNECTION_ERROR";

        return "UNKNOWN_EXTERNAL_ERROR";
    }
    private string? SanitizeInnerException(Exception? ex)
    {
        if (ex == null) return null;

        var msg = ex.Message;

        if (msg.Contains("timeout", StringComparison.OrdinalIgnoreCase))
            return "Timeout en servicio externo";

        if (msg.Contains("connect", StringComparison.OrdinalIgnoreCase))
            return "Fallo de conexión con servicio externo";

        if (msg.Contains("refused", StringComparison.OrdinalIgnoreCase))
            return "Conexión rechazada por servicio externo";

        return "Error externo no clasificado";
    }
}