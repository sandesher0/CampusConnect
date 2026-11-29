// Ref: workflow.md §0 AI Development Guidelines | Feature: Requests
using SharedKernel.Constants;

namespace Api.Requests;

public class NotificationPreferenceItemRequest
{
    public required NotificationType Type { get; init; }

    public required bool IsEnabled { get; init; }
}

public class UpdateNotificationPreferencesRequest
{
    public required IReadOnlyList<NotificationPreferenceItemRequest> Preferences { get; init; }
}
