using FluentValidation;

namespace SportsCommunity.Application.Features.Communities.Commands.CreateCommunity;

public class CreateCommunityCommandValidator : AbstractValidator<CreateCommunityCommand>
{
    public CreateCommunityCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.SportType).NotEmpty();
        RuleFor(x => x.Visibility).Must(v => v is "Public" or "Private" or "InviteOnly");
    }
}
