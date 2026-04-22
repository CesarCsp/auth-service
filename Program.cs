using AuthService.Application.UseCases;
using AuthService.Domain.Repositories;
using AuthService.Domain.Services;
using AuthService.Infrastructure.ExternalServices;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.Persistence.Repositories;
using AuthService.Infrastructure.Redis;
using AuthService.Infrastructure.Security;
using AuthService.Infrastructure.IdGeneration;
using AuthService.Presentation.Middlewares;
using StackExchange.Redis;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Cargar appsettings.json primero
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// 2️⃣ Leer la variable "Environment" del appsettings.json
var environmentFromConfig = builder.Configuration.GetSection("Environment").Value ?? "Development";

// 3️⃣ Establecer la variable de entorno basada en el valor del JSON
Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", environmentFromConfig);

// 4️⃣ Recargar configuración con el ambiente correcto
builder.Configuration.Sources.Clear();
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environmentFromConfig}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// 🎯 LOG VISIBLE DEL AMBIENTE Y ARCHIVO QUE SE ESTÁ USANDO
Console.WriteLine("════════════════════════════════════════════════════════════════");
Console.WriteLine($"🌍 AMBIENTE ACTIVO: {environmentFromConfig}");


// Add services to the container.
builder.Services.AddControllers();  
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext para MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString),
        mySqlOptions =>
        {
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        }));

// Configure Redis
var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
var options = ConfigurationOptions.Parse(redisConnectionString);
options.AbortOnConnectFail = false;
options.ConnectRetry = 3;
options.ConnectTimeout = 5000;
options.KeepAlive = 60;

var redis = ConnectionMultiplexer.Connect(options);
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);

// Register Domain Repositories (Interfaces)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IIdentityRepository, IdentityRepository>();

// Register Domain Services (Interfaces)
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IMicrosoftAuthService, MicrosoftAuthClient>();
builder.Services.AddScoped<IRefreshTokenHasher, RefreshTokenHasher>();
builder.Services.AddScoped<IRedisService, RedisService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();

// Register Application UseCases - Autenticación
builder.Services.AddScoped<ILoginWithPasswordUseCase, LoginWithPasswordUseCase>();
builder.Services.AddScoped<IRefreshTokenUseCase, RefreshTokenUseCase>();    
builder.Services.AddScoped<ILoginWithMicrosoftUseCase, LoginWithMicrosoftUseCase>();
builder.Services.AddScoped<ILogoutUseCase, LogoutUseCase>();

// Register Application UseCases - Gestión (Usuarios, Aplicaciones, Roles)
builder.Services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
builder.Services.AddScoped<ICreateApplicationUseCase, CreateApplicationUseCase>();
builder.Services.AddScoped<ICreateRoleUseCase, CreateRoleUseCase>();
builder.Services.AddScoped<IAssignUserRoleUseCase, AssignUserRoleUseCase>();

// Register Infrastructure Services
builder.Services.AddScoped<IJwtGenerator, JwtGenerator>();
builder.Services.AddScoped<IHashService, HashService>();
builder.Services.AddScoped<IGuidGenerator, GuidGenerator>();

// Configure HttpClientFactory
builder.Services.AddHttpClient();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowApiGateway", policy =>
    {
        policy.WithOrigins(builder.Configuration["AllowedOrigins:ApiGateway"] ?? "*")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔧 MIDDLEWARE DE EXCEPCIONES (PRIMERO - captura todo)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 🔧 MIDDLEWARE DE VALIDACIÓN (DESPUÉS)
app.UseMiddleware<OriginValidationMiddleware>();
app.UseMiddleware<ApiGatewayValidationMiddleware>();

app.UseHttpsRedirection();
app.UseCors("AllowApiGateway");
app.UseAuthorization();
app.MapControllers();

app.Run();
