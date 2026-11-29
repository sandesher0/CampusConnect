// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using Shouldly;
using Xunit;

public class GetNotificationPreferencesFacadeTests
{
    private readonly INotificationPreferenceRepository preferenceRepository = Substitute.For<INotificationPreferenceRepository>();
    private readonly GetNotificationPreferencesFacade sut;

    public GetNotificationPreferencesFacadeTests()
    {
        preferenceRepository
            .GetByUserAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<NotificationPreferenceEntity>());

        sut = new GetNotificationPreferencesFacade(preferenceRepository);
    }

    [Fact]
    public async Task HandleAsync_WhenNoStoredPreferences_ReturnsAllDefaults()
    {
        var ct = new CancellationToken();

        var preferences = await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        preferences.Count.ShouldBe(NotificationTypeDefaults.AllTypes.Count);
        preferences.ShouldAllBe(preference => preference.IsDefault);
        preferences.Single(preference => preference.Type == NotificationType.PasswordChanged)
            .CanDisable.ShouldBeFalse();
    }

    [Fact]
    public async Task HandleAsync_WhenStoredPreferenceExists_OverridesDefault()
    {
        var ct = new CancellationToken();
        preferenceRepository
            .GetByUserAsync(NotificationTestData.DefaultUserId, ct)
            .Returns(new[]
            {
                NotificationTestData.CreatePreferenceEntity(
                    type: NotificationType.CommunityMemberJoined,
                    isEnabled: false)
            });

        var preferences = await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        var stored = preferences.Single(preference => preference.Type == NotificationType.CommunityMemberJoined);
        stored.IsEnabled.ShouldBeFalse();
        stored.IsDefault.ShouldBeFalse();
    }
}
