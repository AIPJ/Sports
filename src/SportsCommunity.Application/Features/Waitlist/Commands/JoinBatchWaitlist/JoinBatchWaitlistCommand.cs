using MediatR;
using SportsCommunity.Application.Features.Waitlist.DTOs;

namespace SportsCommunity.Application.Features.Waitlist.Commands.JoinBatchWaitlist;

public record JoinBatchWaitlistCommand(Guid EventBatchId) : IRequest<WaitlistEntryDto>;
