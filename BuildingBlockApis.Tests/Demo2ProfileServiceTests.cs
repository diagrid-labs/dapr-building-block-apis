extern alias demo2;

using Scenarios = BuildingBlockApis.Tests.ProfileServiceScenarios<demo2::Program, demo2::SocialProfileDetails>;

namespace BuildingBlockApis.Tests;

public class Demo2ProfileServiceTests
{
    private static readonly Scenarios Scenarios = new(
        id => new(
            id,
            "Dapr",
            "https://bit.ly/dapr-discord",
            "https://bsky.app/profile/daprdev.bsky.social",
            "https://www.linkedin.com/company/daprdev"));

    [Fact]
    public Task PostSavesTheProfileToTheStateStore() => Scenarios.PostSavesTheProfileToTheStateStore();

    [Fact]
    public Task GetReturnsTheStoredProfile() => Scenarios.GetReturnsTheStoredProfile();

    [Fact]
    public Task GetReturnsNotFoundForAnUnknownProfile() => Scenarios.GetReturnsNotFoundForAnUnknownProfile();
}
