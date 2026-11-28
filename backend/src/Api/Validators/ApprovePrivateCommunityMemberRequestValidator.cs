namespace Api.Validators;

using Api.Requests;
using FluentValidation;

public class ApprovePrivateCommunityMemberRequestValidator : AbstractValidator<ApprovePrivateCommunityMemberRequest>
{
    public ApprovePrivateCommunityMemberRequestValidator()
    {
        RuleFor(x => x.CommunityId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
    }
}
