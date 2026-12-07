using WorkStudyOS.Shared.Services;
using WorkStudyOS.Web.Components;
using WorkStudyOS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App with Interactive WebAssembly rendering (Section 7.1 of plan).
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Pre-rendering services on the host matching WorkStudyOS.Web.Client.
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<TokenStorage>();
builder.Services.AddScoped<UserSessionState>();
builder.Services.AddScoped(sp =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5100/")
    };
    return new ApiClient(
        http,
        sp.GetRequiredService<TokenStorage>(),
        sp.GetRequiredService<UserSessionState>());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(WorkStudyOS.Shared._Imports).Assembly,
        typeof(WorkStudyOS.Web.Client._Imports).Assembly);

app.Run();
