// Ref: workflow.md §0 AI Development Guidelines | Feature: Validation
namespace Api.Validators;

using Api.Requests;
using FluentValidation;

public class NotificationIdRequestValidator : AbstractValidator<NotificationIdRequest>
{
    public NotificationIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Notification id is required");
    }
}
