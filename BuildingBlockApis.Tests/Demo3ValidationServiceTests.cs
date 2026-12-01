extern alias demo3validation;

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ValidationProgram = demo3validation::Program;

namespace BuildingBlockApis.Tests;

public class Demo3ValidationServiceTests
{
    private sealed class StubProfileService : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = new();
        public List<string> Bodies { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            Bodies.Add(request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
            var response = new HttpResponseMessage(HttpStatusCode.Created);
            response.Headers.Location = new Uri("http://profile/profile/p1");
            return response;
        }
    }

    private static DemoApp<ValidationProgram> AppWith(StubProfileService profileService) => new(services =>
    {
        // The app invokes the profile service through an HttpClient that Dapr service invocation would route.
        services.RemoveAll<HttpClient>();
        services.AddSingleton(new HttpClient(profileService) { BaseAddress = new Uri("http://profile") });
    });

    [Fact]
    public async Task ValidProfileIsForwardedToTheProfileService()
    {
        var profileService = new StubProfileService();
        using var app = AppWith(profileService);

        var response = await app.CreateClient().PostAsJsonAsync("/validate", Profiles.Valid("p1"), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("http://profile/profile/p1", response.Headers.Location?.ToString());
        var request = Assert.Single(profileService.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/profile", request.RequestUri?.AbsolutePath);
        Assert.Contains("\"id\":\"p1\"", Assert.Single(profileService.Bodies));
    }

    [Fact]
    public async Task InvalidProfileIsRejectedWithoutCallingTheProfileService()
    {
        var profileService = new StubProfileService();
        using var app = AppWith(profileService);

        var response = await app.CreateClient().PostAsJsonAsync("/validate", Profiles.WithoutName(), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Contains("Name", problem!.Errors.Keys);
        Assert.Empty(profileService.Requests);
    }
}
