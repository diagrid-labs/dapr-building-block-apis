extern alias demo1;

using Scenarios = BuildingBlockApis.Tests.ProfileServiceScenarios<demo1::Program, demo1::SocialProfileDetails>;

namespace BuildingBlockApis.Tests;

public class Demo1ProfileServiceTests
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
