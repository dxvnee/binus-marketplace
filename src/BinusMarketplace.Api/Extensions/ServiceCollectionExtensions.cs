using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Asp.Versioning;
using BinusMarketplace.Api.Common;
using BinusMarketplace.Api.Features.Auth.Services;
using BinusMarketplace.Api.Features.Comments.Services;
using BinusMarketplace.Api.Features.Notifications.Services;
using BinusMarketplace.Api.Features.Products.Services;
using BinusMarketplace.Api.Features.Profile.Services;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace BinusMarketplace.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void LoadDotEnv()
    {
        var starts = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
        foreach (var start in starts.Distinct())
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 6 && dir is not null; i++, dir = dir.Parent)
            {
                var envPath = Path.Combine(dir.FullName, ".env");
                if (File.Exists(envPath))
                {
                    Env.Load(envPath);
                    return;
                }
            }
        }
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection s)
    {
        s.AddHttpContextAccessor();
        s.AddScoped<ICurrentUser, CurrentUser>();
        s.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        s.AddScoped<ITokenService, JwtTokenService>();
        s.AddScoped<IFileStorage, LocalFileStorage>();

        s.AddScoped<IAuthService, AuthService>();
        s.AddScoped<IProductService, ProductService>();
        s.AddScoped<ICommentService, CommentService>();
        s.AddScoped<INotificationService, NotificationService>();
        s.AddScoped<IProfileService, ProfileService>();

        s.AddMemoryCache();
        s.AddSingleton<INotificationCache, NotificationCache>();
        return s;
    }

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection s)
    {
        s.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.OnRejected = async (context, token) =>
            {
                var response = context.HttpContext.Response;
                if (response.HasStarted) return;
                response.Headers.RetryAfter = "60";
                await response.WriteAsJsonAsync(
                    ApiProblem.Create(context.HttpContext, StatusCodes.Status429TooManyRequests,
                        "Terlalu banyak permintaan, coba lagi nanti"), token);
            };

            o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
            {
                var key = ctx.User.Identity?.IsAuthenticated == true
                    ? ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "authenticated"
                    : ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                });
            });
        });
        return s;
    }

    public static IServiceCollection AddApiVersioningSetup(this IServiceCollection s)
    {
        s.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        return s;
    }

    public static IServiceCollection AddJwtAuth(this IServiceCollection s, IConfiguration config)
    {
        var jwt = config.GetSection("Jwt").Get<JwtSettings>()
            ?? throw new InvalidOperationException("Konfigurasi Jwt belum ditemukan.");

        s.Configure<JwtSettings>(config.GetSection("Jwt"));
        s.Configure<AuthCookieSettings>(config.GetSection(AuthCookieSettings.SectionName));
        s.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
        s.AddAuthorization();
        return s;
    }

    public static IServiceCollection AddClientCors(this IServiceCollection s, IConfiguration config)
    {
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        s.AddCors(o => o.AddPolicy("Client", p => p
            .WithOrigins(origins)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Content-Type", "Authorization")
            .AllowCredentials()
            .SetPreflightMaxAge(TimeSpan.FromHours(1))));
        return s;
    }

    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection s)
    {
        s.AddEndpointsApiExplorer();
        s.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo { Title = "Binus Marketplace API", Version = "v1" });
            o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header
            });
            o.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });

            var xmlPath = Path.Combine(AppContext.BaseDirectory, "BinusMarketplace.Api.xml");
            if (File.Exists(xmlPath))
                o.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        });
        return s;
    }
}