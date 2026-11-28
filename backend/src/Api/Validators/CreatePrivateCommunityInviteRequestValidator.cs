namespace Api.Validators;

using Api.Requests;
using FluentValidation;

public class CreatePrivateCommunityInviteRequestValidator : AbstractValidator<CreatePrivateCommunityInviteRequest>
{
    public CreatePrivateCommunityInviteRequestValidator()
    {
        RuleFor(x => x.CommunityId).NotEmpty();
    }
}
