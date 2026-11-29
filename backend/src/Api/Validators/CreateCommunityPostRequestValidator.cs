namespace Api.Validators;

using Api.Requests;
using FluentValidation;
using SharedKernel.Constants;

public class CreateCommunityPostRequestValidator : AbstractValidator<CreateCommunityPostRequest>
{
    public CreateCommunityPostRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required")
            .MaximumLength(CommunityPostConstants.ContentMaxLength)
            .WithMessage($"Content must not exceed {CommunityPostConstants.ContentMaxLength} characters");
    }
}
