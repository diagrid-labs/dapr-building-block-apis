extern alias demo4validation;

using System.Net;
using System.Net.Http.Json;
using Dapr.Client;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Details = demo4validation::SocialProfileDetails;
using ValidationProgram = demo4validation::Program;

namespace BuildingBlockApis.Tests;

public class Demo4ValidationServiceTests
{
    [Fact]
    public async Task ValidProfileIsPublishedToTheProfilesTopic()
    {
        using var app = new DemoApp<ValidationProgram>();

        var response = await app.CreateClient().PostAsJsonAsync("/validate", Profiles.Valid("p1"), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var expected = new Details(
            "p1",
            "Dapr",
            "https://bit.ly/dapr-discord",
            "https://bsky.app/profile/daprdev.bsky.social",
            "https://www.linkedin.com/company/daprdev");
        await app.Dapr.Received(1).PublishEventAsync<Details>(
            "mypubsub",
            "profiles",
            Arg.Is<Details>(d => d.Equals(expected)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task InvalidProfileIsRejectedAndNothingIsPublished()
    {
        using var app = new DemoApp<ValidationProgram>();

        var response = await app.CreateClient().PostAsJsonAsync("/validate", Profiles.WithoutName(), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Contains("Name", problem!.Errors.Keys);
        Assert.Empty(app.Dapr.ReceivedCalls());
    }
}
