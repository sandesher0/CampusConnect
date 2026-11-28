namespace Api.Validators;

using Api.Requests;
using FluentValidation;

public class JoinPrivateCommunityByInviteRequestValidator : AbstractValidator<JoinPrivateCommunityByInviteRequest>
{
    public JoinPrivateCommunityByInviteRequestValidator()
    {
        RuleFor(x => x.InviteToken)
            .NotEmpty()
            .MinimumLength(8);
    }
}
