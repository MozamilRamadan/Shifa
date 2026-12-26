
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Shifa.API.Authorization;
using Shifa.API.Exceptions;
using Shifa.Infrastructure;
using Shifa.Infrastructure.Authentication;
using Shifa.Infrastructure.Identity;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shifa.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// CORS
var allowedOrigins = new List<string>();

var adminPortalOrigin =
    builder.Configuration["Cors:AdminPortalOrigin"];

if (!string.IsNullOrWhiteSpace(adminPortalOrigin))
{
    allowedOrigins.Add(adminPortalOrigin.TrimEnd('/'));
}

if (builder.Environment.IsDevelopment())
{
    allowedOrigins.Add("http://localhost:5173");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AdminPortal", policy =>
    {
        policy
            .WithOrigins(
                allowedOrigins
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Forwarded Headers for Render
if (builder.Environment.IsProduction())
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto;

        // Render uses dynamic proxy addresses.
        // The application port is not directly exposed to the internet.
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    });
}

builder.Services.AddHealthChecks();

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.ParameterLocation.Header,
            Description = "Enter your JWT token."
        });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// JWT Authentication
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.SecretKey),
        "JWT SecretKey is required.")
    .Validate(
        options => Encoding.UTF8.GetByteCount(options.SecretKey) >= 32,
        "JWT SecretKey must be at least 32 bytes.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Issuer),
        "JWT Issuer is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Audience),
        "JWT Audience is required.")
    .Validate(
        options => options.AccessTokenExpirationMinutes > 0,
        "Access token expiration must be greater than zero.")
    .Validate(
        options => options.RefreshTokenExpirationDays > 0,
        "Refresh token expiration must be greater than zero.")
    .Validate(
        options => options.RefreshTokenGracePeriodSeconds >= 0,
        "Refresh token grace period cannot be negative.")
    .ValidateOnStart();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:SecretKey"]!)),

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? context.Principal?
                        .FindFirst("sub")?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.Fail("Invalid token.");
                    return;
                }

                var userManager = context.HttpContext.RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await userManager.FindByIdAsync(userId);

                if (user is null || !user.IsActive)
                {
                    context.Fail(
                        "Account is inactive or no longer exists.");
                }
            }
        };
    });

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("Auth", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit =
                    builder.Environment.IsEnvironment("Testing")
                        ? 1000
                        : 5,

                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddScoped<
    IAuthorizationHandler,
    PatientOwnerOrAdminHandler>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PatientOwnerOrAdmin", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(
            new PatientOwnerOrAdminRequirement());
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

// Forwarded Headers must run before HTTPS redirection.
if (app.Environment.IsProduction())
{
    app.UseForwardedHeaders();
}

// Apply migrations automatically in integration tests only.
if (app.Environment.IsEnvironment("Testing"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<ShifaDbContext>();

    await dbContext.Database.MigrateAsync();
}

// OpenAPI endpoint in Development only.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Swagger only in Development and Testing.
if (app.Environment.IsDevelopment() ||
    app.Environment.IsEnvironment("Testing"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<int>>>();

    await IdentitySeeder.SeedRolesAsync(roleManager);
}

app.UseHttpsRedirection();
app.UseCors("AdminPortal");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

await AdminSeeder.SeedAsync(
    app.Services,
    app.Configuration);

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
