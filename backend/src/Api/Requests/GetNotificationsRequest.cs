// Ref: workflow.md §0 AI Development Guidelines | Feature: Requests
using SharedKernel.Constants;

namespace Api.Requests;

public class GetNotificationsRequest
{
    public bool UnreadOnly { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = PageRequest.DefaultPageSize;
}
