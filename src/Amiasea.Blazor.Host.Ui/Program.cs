using System.Reflection;
using Amiasea.Blazor.Host.Ui.Components;
using Amiasea.Blazor.Contract.Ui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDiscoveredUiModules(builder.Configuration);

builder.Services.AddHttpClient();
builder.Services.AddHealthChecks().AddCheck<ApiHealthCheck>("api");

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

app.MapHealthChecks("/health");

await WaitForHealthyAsync(app.Services, app.Configuration, CancellationToken.None);

app.Run();

static async Task WaitForHealthyAsync(
    IServiceProvider services,
    IConfiguration configuration,
    CancellationToken cancellationToken)
{
    var timeout = TimeSpan.FromSeconds(
        configuration.GetValue("Health:StartupTimeoutSeconds", 120));
    var interval = TimeSpan.FromSeconds(
        configuration.GetValue("Health:StartupRetryIntervalSeconds", 2));

    var healthCheckService = services.GetRequiredService<HealthCheckService>();
    var deadline = DateTime.UtcNow + timeout;

    while (DateTime.UtcNow < deadline)
    {
        var report = await healthCheckService.CheckHealthAsync(cancellationToken);
        if (report.Status == HealthStatus.Healthy)
        {
            return;
        }

        await Task.Delay(interval, cancellationToken);
    }

    var finalReport = await healthCheckService.CheckHealthAsync(cancellationToken);
    Console.Error.WriteLine($"Host failed to become healthy within {timeout}.");
    foreach (var entry in finalReport.Entries)
    {
        Console.Error.WriteLine($"  {entry.Key}: {entry.Value.Status} - {entry.Value.Description}");
    }

    Environment.Exit(1);
}

sealed class ApiHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ApiHealthCheck(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var graphqlEndpoint = _configuration["Api:GraphQlEndpoint"];
        if (string.IsNullOrWhiteSpace(graphqlEndpoint))
        {
            return HealthCheckResult.Unhealthy("Api__GraphQlEndpoint is not configured.");
        }

        var healthUrl = $"{new Uri(graphqlEndpoint).GetLeftPart(UriPartial.Authority)}/health";

        try
        {
            using var client = _httpClientFactory.CreateClient();
            using var response = await client.GetAsync(healthUrl, cancellationToken);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy($"API returned {(int)response.StatusCode}.")
                : HealthCheckResult.Unhealthy($"API returned {(int)response.StatusCode}.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("API health probe failed.", ex);
        }
    }
}
