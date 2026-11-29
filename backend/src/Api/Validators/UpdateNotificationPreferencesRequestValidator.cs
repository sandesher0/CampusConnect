// Ref: workflow.md §0 AI Development Guidelines | Feature: Validation
namespace Api.Validators;

using Api.Requests;
using FluentValidation;
using SharedKernel.Constants;

public class UpdateNotificationPreferencesRequestValidator
    : AbstractValidator<UpdateNotificationPreferencesRequest>
{
    public UpdateNotificationPreferencesRequestValidator()
    {
        RuleFor(x => x.Preferences)
            .NotNull()
            .WithMessage("Preferences are required")
            .NotEmpty()
            .WithMessage("At least one preference is required");

        RuleFor(x => x.Preferences)
            .Must(preferences =>
                preferences is null ||
                preferences.Select(preference => preference.Type).Distinct().Count() == preferences.Count)
            .WithMessage("Duplicate notification types are not allowed");

        RuleForEach(x => x.Preferences)
            .ChildRules(item =>
            {
                item.RuleFor(preference => preference.Type)
                    .IsInEnum()
                    .WithMessage("Invalid notification type");
            });

        RuleForEach(x => x.Preferences)
            .Must(preference =>
                preference.IsEnabled || NotificationTypeDefaults.CanDisable(preference.Type))
            .WithMessage("This notification type cannot be disabled");
    }
}
