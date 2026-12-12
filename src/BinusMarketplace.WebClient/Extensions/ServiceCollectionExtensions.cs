using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Services;
using BinusMarketplace.WebClient.Services.Api;
using BinusMarketplace.WebClient.Services.Auth;
using BinusMarketplace.WebClient.Services.Toast;
using Microsoft.AspNetCore.Components.Authorization;

namespace BinusMarketplace.WebClient.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebClient(this IServiceCollection services, IConfiguration configuration)
    {
        var options = new ApiOptions(configuration["Api:BaseUrl"] ?? "https://localhost:7100");

        services.AddSingleton(options);
        services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(options.BaseUrl) });
        services.AddScoped<IApiClient, ApiClient>();
        services.AddScoped<AssetUrl>();

        // Autentikasi & state sesi
        services.AddAuthorizationCore();
        services.AddScoped<ISessionStore, LocalStorageSessionStore>();
        services.AddScoped<IAuthSession, AuthSession>();
        services.AddScoped<AuthenticationStateProvider, SessionAuthenticationStateProvider>();

        // Use-case per fitur
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IToastService, ToastService>();

        return services;
    }
}
