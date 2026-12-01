using Dapr.Workflow;
using NSubstitute;
using WorkflowService.Activities;
using WorkflowService.Models;
using WorkflowService.Workflows;

namespace BuildingBlockApis.Tests;

public class ProfileWorkflowTests
{
    private static readonly SocialProfileDetails Profile = new(
        "p1", "Dapr", "discord", "bluesky", "linkedin");

    private static WorkflowContext ContextAnswering(ValidationResult validation)
    {
        var context = Substitute.For<WorkflowContext>();
        context.CallActivityAsync<ValidationResult>(
                nameof(ValidationActivity), Arg.Any<SocialProfileDetails>(), Arg.Any<WorkflowTaskOptions?>())
            .Returns(validation);
        context.CallActivityAsync<StorageResult>(
                nameof(StorageActivity), Arg.Any<SocialProfileDetails>(), Arg.Any<WorkflowTaskOptions?>())
            .Returns(new StorageResult(true, "Profile p1 saved to state store."));
        context.CallActivityAsync<NotificationResult>(
                nameof(NotificationActivity), Arg.Any<NotificationInput>(), Arg.Any<WorkflowTaskOptions?>())
            .Returns(new NotificationResult(true, "Notification sent successfully."));
        return context;
    }

    [Fact]
    public async Task ValidProfileRunsValidationStorageAndNotificationInOrder()
    {
        var context = ContextAnswering(new ValidationResult(true, "Validation successful"));

        var result = await new ProfileWorkflow().RunAsync(context, Profile);

        Assert.Equal(new ProfileWorkflowResult(true, "Workflow completed successfully.", "p1"), result);

        var activityNames = context.ReceivedCalls()
            .Where(call => call.GetMethodInfo().Name == nameof(WorkflowContext.CallActivityAsync))
            .Select(call => (string)call.GetArguments()[0]!)
            .ToArray();
        Assert.Equal(
            [nameof(ValidationActivity), nameof(StorageActivity), nameof(NotificationActivity)],
            activityNames);

        await context.Received(1).CallActivityAsync<ValidationResult>(
            nameof(ValidationActivity), Profile, Arg.Any<WorkflowTaskOptions?>());
        await context.Received(1).CallActivityAsync<StorageResult>(
            nameof(StorageActivity), Profile, Arg.Any<WorkflowTaskOptions?>());
        await context.Received(1).CallActivityAsync<NotificationResult>(
            nameof(NotificationActivity),
            new NotificationInput("Validation successful", "Profile p1 saved to state store."),
            Arg.Any<WorkflowTaskOptions?>());
    }

    [Fact]
    public async Task InvalidProfileStopsAfterValidation()
    {
        var context = ContextAnswering(new ValidationResult(false, "'Name' must not be empty."));

        var result = await new ProfileWorkflow().RunAsync(context, Profile);

        Assert.Equal(new ProfileWorkflowResult(false, "'Name' must not be empty.", null), result);
        await context.DidNotReceive().CallActivityAsync<StorageResult>(
            Arg.Any<string>(), Arg.Any<object?>(), Arg.Any<WorkflowTaskOptions?>());
        await context.DidNotReceive().CallActivityAsync<NotificationResult>(
            Arg.Any<string>(), Arg.Any<object?>(), Arg.Any<WorkflowTaskOptions?>());
    }
}
