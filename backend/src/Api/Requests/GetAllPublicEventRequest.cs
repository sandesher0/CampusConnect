using SharedKernel.Constants;

namespace Api.Requests;

public class GetAllPublicEventRequest
{
    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = PageRequest.DefaultPageSize;

    public EventCategory? Category { get; init; }

    public DateTimeOffset? FromDate { get; init; }

    public DateTimeOffset? ToDate { get; init; }
}
