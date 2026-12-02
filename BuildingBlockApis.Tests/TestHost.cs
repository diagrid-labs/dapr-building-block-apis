using Dapr.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace BuildingBlockApis.Tests;

/// <summary>
/// Starts one of the demo apps in memory, with DaprClient replaced by a substitute so no sidecar is needed.
/// </summary>
internal sealed class DemoApp<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private readonly Action<IServiceCollection>? _configure;

    public DemoApp(Action<IServiceCollection>? configure = null)
    {
        _configure = configure;
        Dapr = Substitute.For<DaprClient>();
    }

    public DaprClient Dapr { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DaprClient>();
            services.AddSingleton(Dapr);
            _configure?.Invoke(services);
        });
    }
}

internal static class Profiles
{
    public static object Valid(string id = "p1") => new
    {
        id,
        name = "Dapr",
        discord = "https://bit.ly/dapr-discord",
        bluesky = "https://bsky.app/profile/daprdev.bsky.social",
        linkedin = "https://www.linkedin.com/company/daprdev"
    };

    public static object WithoutName(string id = "p1") => new
    {
        id,
        name = "",
        discord = "https://bit.ly/dapr-discord",
        bluesky = "https://bsky.app/profile/daprdev.bsky.social",
        linkedin = "https://www.linkedin.com/company/daprdev"
    };
}
