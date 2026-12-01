using System.Net;
using System.Net.Http.Json;
using Dapr.Client;
using NSubstitute;

namespace BuildingBlockApis.Tests;

/// <summary>
/// The ProfileService in Demo1 to Demo4 has the same two endpoints: POST /profile saves the profile
/// to the "mystatestore" state store, GET /profile/{id} reads it back.
/// </summary>
internal sealed class ProfileServiceScenarios<TProgram, TDetails>
    where TProgram : class
    where TDetails : class
{
    private const string StateStore = "mystatestore";

    private readonly Func<string, TDetails> _newProfile;
    private readonly bool _returnsLocation;

    /// <param name="returnsLocation">Demo1 to Demo3 return a Location header, Demo4 returns a bare 201.</param>
    public ProfileServiceScenarios(Func<string, TDetails> newProfile, bool returnsLocation = true)
    {
        _newProfile = newProfile;
        _returnsLocation = returnsLocation;
    }

    private TDetails NewProfile(string id) => _newProfile(id);

    public async Task PostSavesTheProfileToTheStateStore()
    {
        using var app = new DemoApp<TProgram>();
        var client = app.CreateClient();

        var response = await client.PostAsJsonAsync("/profile", Profiles.Valid("p1"), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        if (_returnsLocation)
        {
            Assert.EndsWith("/profile/p1", response.Headers.Location?.ToString());
        }

        var expected = NewProfile("p1");
        await app.Dapr.Received(1).SaveStateAsync<TDetails>(
            StateStore,
            "p1",
            Arg.Is<TDetails>(d => d.Equals(expected)),
            Arg.Any<StateOptions?>(),
            Arg.Any<IReadOnlyDictionary<string, string>?>(),
            Arg.Any<CancellationToken>());
    }

    public async Task GetReturnsTheStoredProfile()
    {
        using var app = new DemoApp<TProgram>();
        var stored = NewProfile("p1");
        app.Dapr.GetStateAsync<TDetails>(
                StateStore,
                "p1",
                Arg.Any<ConsistencyMode?>(),
                Arg.Any<IReadOnlyDictionary<string, string>?>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(stored));
        var client = app.CreateClient();

        var response = await client.GetAsync("/profile/p1", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<TDetails>(TestContext.Current.CancellationToken);
        Assert.Equal(stored, body);
    }

    public async Task GetReturnsNotFoundForAnUnknownProfile()
    {
        using var app = new DemoApp<TProgram>();
        app.Dapr.GetStateAsync<TDetails>(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<ConsistencyMode?>(),
                Arg.Any<IReadOnlyDictionary<string, string>?>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<TDetails>(null!));
        var client = app.CreateClient();

        var response = await client.GetAsync("/profile/unknown", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
