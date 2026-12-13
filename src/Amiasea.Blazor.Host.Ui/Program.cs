using System.Reflection;
using Amiasea.Blazor.Host.Ui.Components;
using Amiasea.Blazor.Contract.Ui;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDiscoveredUiModules(builder.Configuration);

var app = builder.Build();

var supportedCultures = new[] { "en-US" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();

var moduleAssemblies = app.Services
    .GetRequiredService<IEnumerable<IUiModule>>()
    .Select(m => m.ComponentAssembly);

Assembly[] additionalAssemblies =
[
    typeof(Amiasea.Blazor.Host.Ui.Client._Imports).Assembly,
    .. moduleAssemblies
];

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(additionalAssemblies.ToArray());

app.Run();
