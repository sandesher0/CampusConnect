using SharedKernel.Constants;

namespace Modules.Events.Domain;

public sealed record GetAllPublicEventFilter(
    EventCategory? Category,
    DateTimeOffset? FromDate,
    DateTimeOffset? ToDate);
