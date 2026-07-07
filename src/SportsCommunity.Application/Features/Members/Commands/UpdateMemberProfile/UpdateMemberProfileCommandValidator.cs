using FluentValidation;

namespace SportsCommunity.Application.Features.Members.Commands.UpdateMemberProfile;

public class UpdateMemberProfileCommandValidator : AbstractValidator<UpdateMemberProfileCommand>
{
    public UpdateMemberProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.AddressLine).NotEmpty().MaximumLength(500);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Pincode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.PlayLevel).NotEmpty()
            .Must(l => l is "Beginner" or "Intermediate" or "Advanced")
            .WithMessage("Play level must be Beginner, Intermediate, or Advanced.");
        RuleFor(x => x.Gender).NotEmpty()
            .Must(g => g is "Male" or "Female" or "Other")
            .WithMessage("Gender must be Male, Female, or Other.");
        RuleFor(x => x.FavoriteSports).NotEmpty();
        RuleFor(x => x.DateOfBirth).NotNull();
    }
}
