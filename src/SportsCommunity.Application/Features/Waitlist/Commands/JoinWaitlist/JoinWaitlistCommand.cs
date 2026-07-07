using MediatR;
using SportsCommunity.Application.Features.Waitlist.DTOs;

namespace SportsCommunity.Application.Features.Waitlist.Commands.JoinWaitlist;

public record JoinWaitlistCommand(Guid GameId) : IRequest<WaitlistEntryDto>;
