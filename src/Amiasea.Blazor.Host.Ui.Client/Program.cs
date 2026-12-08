using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddDiscoveredUiModules(builder.Configuration);

await builder.Build().RunAsync();
