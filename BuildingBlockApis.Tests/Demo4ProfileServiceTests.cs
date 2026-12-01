extern alias demo4profile;

using Scenarios = BuildingBlockApis.Tests.ProfileServiceScenarios<demo4profile::Program, demo4profile::SocialProfileDetails>;

namespace BuildingBlockApis.Tests;

public class Demo4ProfileServiceTests
{
    private static readonly Scenarios Scenarios = new(
        id => new(
            id,
            "Dapr",
            "https://bit.ly/dapr-discord",
            "https://bsky.app/profile/daprdev.bsky.social",
            "https://www.linkedin.com/company/daprdev"),
        returnsLocation: false);

    [Fact]
    public Task PostSavesTheProfileToTheStateStore() => Scenarios.PostSavesTheProfileToTheStateStore();

    [Fact]
    public Task GetReturnsTheStoredProfile() => Scenarios.GetReturnsTheStoredProfile();

    [Fact]
    public Task GetReturnsNotFoundForAnUnknownProfile() => Scenarios.GetReturnsNotFoundForAnUnknownProfile();
}
