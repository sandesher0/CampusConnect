// Ref: workflow.md §0 AI Development Guidelines | Feature: TestData
namespace Modules.Notifications.Tests.TestData;

public sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset now;

    public FixedTimeProvider(DateTimeOffset now)
    {
        this.now = now;
    }

    public override DateTimeOffset GetUtcNow() => now;
}
