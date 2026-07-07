using FluentValidation;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Commands.CreateEvent;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.CommunityId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.VenueName).NotEmpty().MaximumLength(300);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EventDate).NotEmpty();
        RuleFor(x => x.SportType).NotEmpty();
        RuleForEach(x => x.TimeSlots).ChildRules(slot =>
        {
            slot.RuleFor(s => s.StartTime).LessThan(s => s.EndTime)
                .WithMessage("Time slot start time must be before end time.");
            slot.RuleFor(s => s.DisplayOrder).GreaterThanOrEqualTo(0);
            slot.RuleForEach(s => s.Batches).ChildRules(batch =>
            {
                batch.RuleFor(b => b.BatchName).NotEmpty().MaximumLength(150);
                batch.RuleFor(b => b.SkillLevel).NotEmpty().MaximumLength(100);
                batch.RuleFor(b => b.MaxSlots).GreaterThan(0);
                batch.RuleFor(b => b.PricePerPlayer).GreaterThanOrEqualTo(0);
                batch.RuleFor(b => b.WaitlistLimit).GreaterThanOrEqualTo(0);
            });
        });
    }
}
