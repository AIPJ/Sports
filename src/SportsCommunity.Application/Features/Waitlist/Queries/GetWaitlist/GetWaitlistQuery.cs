using MediatR;
using SportsCommunity.Application.Features.Waitlist.DTOs;

namespace SportsCommunity.Application.Features.Waitlist.Queries.GetWaitlist;

public record GetWaitlistQuery(Guid GameId) : IRequest<IReadOnlyList<WaitlistEntryDto>>;
