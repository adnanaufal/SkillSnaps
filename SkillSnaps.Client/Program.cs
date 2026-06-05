using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SkillSnaps.Client;
using SkillSnaps.Client.Services;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API base address — can be overridden by wwwroot/appsettings.json
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "http://localhost:5241/";

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseAddress)
});

// Local storage for token persistence
builder.Services.AddBlazoredLocalStorage();

// Auth services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthProvider>();
builder.Services.AddScoped<PortfolioUserService>();

// Enable [Authorize] and role-based UI
builder.Services.AddAuthorizationCore();

// App services
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<UserSessionService>();
builder.Services.AddScoped<ToastService>();

await builder.Build().RunAsync();
