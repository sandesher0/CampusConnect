// Ref: workflow.md §0 AI Development Guidelines | Feature: Validation
namespace Api.Validators;

using Api.Requests;
using FluentValidation;
using SharedKernel.Constants;

public class GetNotificationsRequestValidator : AbstractValidator<GetNotificationsRequest>
{
    public GetNotificationsRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be at least 1");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PageRequest.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PageRequest.MaxPageSize}");
    }
}
