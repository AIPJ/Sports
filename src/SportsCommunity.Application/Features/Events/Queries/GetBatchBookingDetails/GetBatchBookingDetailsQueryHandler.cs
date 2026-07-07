using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Queries.GetBatchBookingDetails;

public class GetBatchBookingDetailsQueryHandler : IRequestHandler<GetBatchBookingDetailsQuery, BatchBookingDetailsDto>
{
    private readonly IApplicationDbContext _context;

    public GetBatchBookingDetailsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<BatchBookingDetailsDto> Handle(
        GetBatchBookingDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var batch = await _context.EventBatches
            .AsNoTracking()
            .Include(b => b.EventTimeSlot)
                .ThenInclude(t => t.EventSession)
                    .ThenInclude(e => e.Community)
            .FirstOrDefaultAsync(b => b.Id == request.BatchId, cancellationToken)
            ?? throw new NotFoundException("EventBatch", request.BatchId);

        var session = batch.EventTimeSlot.EventSession;
        if (session.Status != EventSessionStatus.Published)
            throw new NotFoundException("EventBatch", request.BatchId);

        var booked = await EventBatchCapacity.GetActiveCountAsync(_context, batch.Id, DateTime.UtcNow, cancellationToken);

        return new BatchBookingDetailsDto(
            batch.Id,
            session.Id,
            session.Title,
            session.SportType.ToString(),
            session.Community.Name,
            session.VenueName,
            session.VenueAddress,
            session.City,
            session.EventDate,
            batch.EventTimeSlot.StartTime,
            batch.EventTimeSlot.EndTime,
            batch.BatchName,
            batch.SkillLevel.ToString(),
            batch.PricePerPlayer,
            batch.MaxSlots,
            booked,
            Math.Max(0, batch.MaxSlots - booked),
            batch.Status.ToString(),
            batch.WaitlistEnabled);
    }
}
