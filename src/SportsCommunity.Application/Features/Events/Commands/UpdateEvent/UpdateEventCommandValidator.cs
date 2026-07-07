using FluentValidation;

namespace SportsCommunity.Application.Features.Events.Commands.UpdateEvent;

public class UpdateEventCommandValidator : AbstractValidator<UpdateEventCommand>
{
    public UpdateEventCommandValidator()
    {
        RuleFor(x => x.EventId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.VenueName).NotEmpty().MaximumLength(300);
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.EventDate).NotEmpty();
    }
}
