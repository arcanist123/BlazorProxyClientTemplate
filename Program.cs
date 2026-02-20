using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using MyApp.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var l_apiBaseUrl = builder.Configuration["ApiBaseUrl"];

if (!string.IsNullOrEmpty(l_apiBaseUrl))
{
    builder.Services.AddScoped(i_sp => new HttpClient { BaseAddress = new Uri(l_apiBaseUrl) });
}
else
{
    builder.Services.AddScoped(i_sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
}

builder.Services.AddFluentUIComponents();

await builder.Build().RunAsync();
