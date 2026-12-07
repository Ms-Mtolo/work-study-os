using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WorkStudyOS.Shared.Services;
using WorkStudyOS.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5100/";

builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddSingleton<TokenStorage>();
builder.Services.AddSingleton<UserSessionState>();
builder.Services.AddScoped(sp =>
{
    var http = new HttpClient { BaseAddress = new Uri(apiBaseUrl) };
    return new ApiClient(
        http,
        sp.GetRequiredService<TokenStorage>(),
        sp.GetRequiredService<UserSessionState>());
});

await builder.Build().RunAsync();
