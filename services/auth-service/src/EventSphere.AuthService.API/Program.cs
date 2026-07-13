using EventSphere.AuthService.Application;
using EventSphere.AuthService.Infrastructure;
using EventSphere.AuthService.API.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Serilog;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

// =============================================================================
// EventSphere Auth Service — Program.cs
//
// This file wires everything together. In .NET 8 minimal hosting, Program.cs
// replaces both Startup.cs and Program.cs from previous versions.
//
// Philosophy: Keep Program.cs thin — delegate registration to extension methods.
// Each extension method group (AddInfrastructure, AddSwagger etc.) is in
// the Extensions/ folder, keeping Program.cs readable.
// =============================================================================

// Bootstrap Serilog first — catch startup errors in logs
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting EventSphere Auth Service...");

    var builder = WebApplication.CreateBuilder(args);

    // -------------------------------------------------------------------------
    // Serilog — structured logging
    // Reads configuration from appsettings.json [Serilog] section
    // In production: sinks to Application Insights + Azure Monitor
    // In development: sinks to Console (structured) + Seq (UI at :8080)
    // -------------------------------------------------------------------------
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Service", "auth-service")
            .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName);
    });

    // -------------------------------------------------------------------------
    // Azure Key Vault (Production Only)
    // Managed Identity — no credentials in config files
    // -------------------------------------------------------------------------
    if (!builder.Environment.IsDevelopment())
    {
        var keyVaultUri = builder.Configuration["KeyVault:Uri"];
        if (string.IsNullOrWhiteSpace(keyVaultUri))
        {
            throw new InvalidOperationException("KeyVault:Uri is not configured or is empty.");
        }

        builder.Configuration.AddAzureKeyVault(
            new Uri(keyVaultUri),
            new Azure.Identity.DefaultAzureCredential());
    }

    // -------------------------------------------------------------------------
    // Services registration
    // -------------------------------------------------------------------------

    builder.Services.AddControllers();

    // CORS — explicit origins only; no wildcard in production
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("EventSphereFrontend", policy =>
        {
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? Array.Empty<string>();

            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();  // Required for httpOnly cookies
        });
    });

    // Rate Limiting — ASP.NET Core 8 built-in
    // Auth endpoints are prime targets for brute force — rate limit them
    builder.Services.AddRateLimiter(options =>
    {
        // Login endpoint: 5 attempts per minute per IP
        options.AddFixedWindowLimiter("AuthPolicy", limiterOptions =>
        {
            limiterOptions.PermitLimit = 5;
            limiterOptions.Window = TimeSpan.FromMinutes(1);
            limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            limiterOptions.QueueLimit = 0;
        });

        // General API: 100 requests per minute per IP
        options.AddFixedWindowLimiter("GeneralPolicy", limiterOptions =>
        {
            limiterOptions.PermitLimit = 100;
            limiterOptions.Window = TimeSpan.FromMinutes(1);
        });

        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    });

    // Swagger / OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new()
        {
            Title = "EventSphere Auth Service API",
            Version = "v1",
            Description = "Authentication and authorization service for EventSphere platform"
        });

        options.AddSecurityDefinition("Bearer", new()
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter JWT token (without 'Bearer ' prefix)"
        });

        options.AddSecurityRequirement(new()
        {
            {
                new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
                Array.Empty<string>()
            }
        });

        // Include XML comments for Swagger documentation
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
    });

    // Application Insights
    builder.Services.AddApplicationInsightsTelemetry(options =>
    {
        options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
    });

    // Application Layer registration
    builder.Services.AddApplication();

    // Infrastructure registration (DI wiring)
    builder.Services.AddInfrastructure(builder.Configuration);

    // Authentication setup
    builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            var jwtSection = builder.Configuration.GetSection("Jwt");
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var publicKeyPem = jwtSection["PublicKeyPem"];
            var publicKeyPath = jwtSection["PublicKeyPath"] ?? "keys/public.pem";

            var rsa = System.Security.Cryptography.RSA.Create();
            if (!string.IsNullOrWhiteSpace(publicKeyPem))
            {
                rsa.ImportFromPem(publicKeyPem);
            }
            else
            {
                rsa.ImportFromPem(File.ReadAllText(publicKeyPath));
            }

            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.RsaSecurityKey(rsa)
            };
        });

    // Health checks
    builder.Services.AddHealthChecks()
        .AddSqlServer(
            connectionString: builder.Configuration.GetConnectionString("DefaultConnection")!,
            name: "sql-server",
            tags: ["db", "sql"]);

    // -------------------------------------------------------------------------
    // Middleware pipeline
    // Order matters! This is a common source of bugs.
    // -------------------------------------------------------------------------
    var app = builder.Build();

    // Global exception handling — must be FIRST
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Correlation ID — must be early to propagate through request
    app.UseMiddleware<CorrelationIdMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth Service v1");
            options.DisplayRequestDuration();
        });
    }

    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
            diagnosticContext.Set("CorrelationId",
                httpContext.Request.Headers["X-Correlation-ID"].FirstOrDefault() ?? "");
        };
    });

    app.UseHttpsRedirection();
    app.UseCors("EventSphereFrontend");
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // Health check endpoints
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        Predicate = _ => true,
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = hc => hc.Tags.Contains("db"),
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = _ => false  // Liveness check — just returns healthy if process is running
    });

    // JWKS endpoint — exposes public key for other services
    app.MapGet("/.well-known/jwks.json", (
        EventSphere.AuthService.Application.Interfaces.ITokenService tokenService) =>
    {
        return Results.Content(tokenService.GetPublicKeyJwks(), "application/json");
    })
    .WithName("GetJwks")
    .WithOpenApi();

    Log.Information("Auth Service starting on port 8080...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Auth Service failed to start.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

// Required for integration tests — allows WebApplicationFactory to reference Program
public partial class Program { }
