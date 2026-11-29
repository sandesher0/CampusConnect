// Ref: workflow.md §0 AI Development Guidelines | Feature: Requests
namespace Api.Requests;

public class NotificationIdRequest
{
    public required Guid Id { get; init; }
}
