public static class ErrorCodes
{
    // 🔐 AUTH / NEGOCIO
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string InvalidToken = "INVALID_TOKEN";
    public const string TokenExpired = "TOKEN_EXPIRED";
    public const string UserNotFound = "USER_NOT_FOUND";

    // ⚙️ VALIDACIÓN
    public const string ValidationError = "VALIDATION_ERROR";
    public const string ConfigurationError = "CONFIGURATION_ERROR";
    public const string AppNotFound = "APP_NOT_FOUND";
    public const string ApplicationAlreadyExists = "APPLICATION_ALREADY_EXISTS";
    public const string RoleAlreadyExists = "ROLE_ALREADY_EXISTS";

    // 📦 INFRAESTRUCTURA - REDIS
    public const string RedisError = "REDIS_ERROR";
    public const string RedisSaveFailed = "REDIS_SAVE_FAILED";
    public const string RedisDeserializationError = "REDIS_DESERIALIZATION_ERROR";

    // 🗄️ INFRAESTRUCTURA - BD
    public const string DatabaseError = "DATABASE_ERROR";

    // 🌐 EXTERNOS
    public const string ExternalApiError = "EXTERNAL_API_ERROR";
    public const string PaymentTimeout = "PAYMENT_TIMEOUT";
}