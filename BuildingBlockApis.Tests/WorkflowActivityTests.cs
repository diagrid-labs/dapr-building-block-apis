using Dapr.Client;
using Dapr.Workflow;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using WorkflowService.Activities;
using WorkflowService.Models;
using WorkflowService.Validators;

namespace BuildingBlockApis.Tests;

public class WorkflowActivityTests
{
    private static readonly SocialProfileDetails Profile = new(
        "p1", "Dapr", "discord", "bluesky", "linkedin");

    // None of the activities read the context, and WorkflowActivityContext has no constructor a substitute can use.
    private static WorkflowActivityContext Context() => null!;

    [Fact]
    public async Task ValidationActivityAcceptsACompleteProfile()
    {
        var activity = new ValidationActivity(
            new SocialProfileDetailsValidator(), NullLogger<ValidationActivity>.Instance);

        var result = await activity.RunAsync(Context(), Profile);

        Assert.Equal(new ValidationResult(true, "Validation successful"), result);
    }

    [Fact]
    public async Task ValidationActivityJoinsTheErrorMessagesOfAnIncompleteProfile()
    {
        var activity = new ValidationActivity(
            new SocialProfileDetailsValidator(), NullLogger<ValidationActivity>.Instance);

        var result = await activity.RunAsync(Context(), Profile with { Name = "", Linkedin = "" });

        Assert.False(result.IsValid);
        Assert.Equal("'Name' must not be empty.; 'Linkedin' must not be empty.", result.Message);
    }

    [Fact]
    public async Task StorageActivitySavesTheProfileToTheStateStore()
    {
        var dapr = Substitute.For<DaprClient>();
        var activity = new StorageActivity(dapr, NullLogger<StorageActivity>.Instance);

        var result = await activity.RunAsync(Context(), Profile);

        Assert.Equal(new StorageResult(true, "Profile p1 saved to state store."), result);
        await dapr.Received(1).SaveStateAsync(
            "mystatestore",
            "p1",
            Profile,
            Arg.Any<StateOptions?>(),
            Arg.Any<IReadOnlyDictionary<string, string>?>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotificationActivityReportsSuccess()
    {
        var activity = new NotificationActivity(NullLogger<NotificationActivity>.Instance);

        var result = await activity.RunAsync(Context(), new NotificationInput("validated", "stored"));

        Assert.Equal(new NotificationResult(true, "Notification sent successfully."), result);
    }
}
