using Microsoft.Extensions.Logging;
using WorkStudyOS.Maui.Services;
using WorkStudyOS.Shared.Services;

namespace WorkStudyOS.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Shared services — mobile talks to the exact same ASP.NET Core API (Rule 1 & 2).
        builder.Services.AddSingleton<IFormFactor, FormFactor>();
        builder.Services.AddSingleton<TokenStorage>();
        builder.Services.AddSingleton<UserSessionState>();
        builder.Services.AddScoped(sp =>
        {
            // Android emulator reaches host localhost via 10.0.2.2; replace with Azure URL in production.
            var defaultUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5100/"
                : "http://localhost:5100/";
            var http = new HttpClient { BaseAddress = new Uri(defaultUrl) };
            return new ApiClient(
                http,
                sp.GetRequiredService<TokenStorage>(),
                sp.GetRequiredService<UserSessionState>());
        });

        return builder.Build();
    }
}
