using Api.Requests;
using FluentValidation;
using SharedKernel.Constants;

namespace Api.Validators;

public class GetAllPublicEventRequestValidator : AbstractValidator<GetAllPublicEventRequest>
{
    public GetAllPublicEventRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be at least 1");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PageRequest.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PageRequest.MaxPageSize}");

        RuleFor(x => x.Category)
            .IsInEnum()
            .When(x => x.Category.HasValue)
            .WithMessage("Invalid event category");

        RuleFor(x => x)
            .Must(x => x.FromDate <= x.ToDate)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithName("FromDate")
            .WithMessage("FromDate must be earlier than or equal to ToDate");
    }
}
