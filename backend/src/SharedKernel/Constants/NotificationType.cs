using System.Text.Json.Serialization;

namespace SharedKernel.Constants;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum NotificationType
{
    CommunityJoinRequested,
    CommunityMemberApproved,
    CommunityMemberJoined,
    CommunityMemberLimitReached,
    NewCommunityEvent,
    EventReservationReceived,
    EventReservationCancelled,
    EventCapacityReached,
    EventStartingSoon,
    PasswordChanged
}
