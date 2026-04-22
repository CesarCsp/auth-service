namespace AuthService.Presentation.Responses;

/// <summary>
/// Respuesta estándar para todas las APIs del sistema
/// </summary>
/// <typeparam name="T">Tipo de datos que contiene la respuesta</typeparam>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = default!;
    public string? ErrorCode { get; set; }
    public T? Data { get; set; }

    /// <summary>
    /// Crea una respuesta exitosa con datos
    /// </summary>
    public static ApiResponse<T> Ok(T data, string message = "Operación exitosa")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            ErrorCode = null
        };
    }

    /// <summary>
    /// Crea una respuesta exitosa sin datos
    /// </summary>
    public static ApiResponse<T> Ok(string message = "Operación exitosa")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = default,
            ErrorCode = null
        };
    }

    /// <summary>
    /// Crea una respuesta de error
    /// </summary>
    public static ApiResponse<T> Fail(string message, string errorCode)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            ErrorCode = errorCode,
            Data = default
        };
    }
}

/// <summary>
/// Respuesta sin datos (para operaciones que no retornan información)
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    public new static ApiResponse Ok(string message = "Operación exitosa")
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Data = null,
            ErrorCode = null
        };
    }

    public new static ApiResponse Fail(string message, string errorCode)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            ErrorCode = errorCode,
            Data = null
        };
    }
}