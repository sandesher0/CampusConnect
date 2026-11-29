namespace Modules.Notifications.Constants;

public static class NotificationTemplates
{
    public const string CommunityJoinRequestedTitle = "New community join request";
    public static string CommunityJoinRequestedMessage(string communityName) =>
        $"A user requested to join {communityName}.";

    public const string CommunityMemberApprovedTitle = "Community join request approved";
    public static string CommunityMemberApprovedMessage(string communityName) =>
        $"Your request to join {communityName} was approved.";

    public const string CommunityMemberJoinedTitle = "New community member";
    public static string CommunityMemberJoinedMessage(string communityName) =>
        $"A new member joined {communityName}.";

    public const string CommunityMemberLimitReachedTitle = "Community member limit reached";
    public static string CommunityMemberLimitReachedMessage(string communityName) =>
        $"{communityName} has reached its maximum member limit.";

    public const string NewCommunityEventTitle = "New community event";
    public static string NewCommunityEventMessage(string eventTitle, string communityName) =>
        $"New event \"{eventTitle}\" was created in {communityName}.";

    public const string EventReservationReceivedTitle = "New event reservation";
    public static string EventReservationReceivedMessage(string eventTitle) =>
        $"A new reservation was made for \"{eventTitle}\".";

    public const string EventReservationCancelledTitle = "Event reservation cancelled";
    public static string EventReservationCancelledMessage(string eventTitle) =>
        $"A reservation was cancelled for \"{eventTitle}\".";

    public const string EventCapacityReachedTitle = "Event capacity reached";
    public static string EventCapacityReachedMessage(string eventTitle) =>
        $"\"{eventTitle}\" has reached full capacity.";

    public const string EventStartingSoonTitle = "Event starting soon";
    public static string EventStartingSoonMessage(string eventTitle, DateTimeOffset eventDate) =>
        $"Your event \"{eventTitle}\" starts at {eventDate:yyyy-MM-dd HH:mm} UTC.";

    public const string PasswordChangedTitle = "Password changed";
    public const string PasswordChangedMessage = "Your password was changed successfully.";
}
