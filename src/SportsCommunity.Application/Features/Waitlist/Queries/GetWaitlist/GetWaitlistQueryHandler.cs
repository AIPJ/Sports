using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Waitlist.DTOs;

namespace SportsCommunity.Application.Features.Waitlist.Queries.GetWaitlist;

public class GetWaitlistQueryHandler : IRequestHandler<GetWaitlistQuery, IReadOnlyList<WaitlistEntryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetWaitlistQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<WaitlistEntryDto>> Handle(
        GetWaitlistQuery request, CancellationToken cancellationToken)
    {
        var exists = await _context.Games.AnyAsync(g => g.Id == request.GameId, cancellationToken);
        if (!exists)
            throw new NotFoundException(nameof(Domain.Entities.Game), request.GameId);

        return await _context.WaitlistEntries
            .Where(w => w.GameId == request.GameId && !w.IsPromoted)
            .OrderBy(w => w.QueuePosition)
            .Select(w => new WaitlistEntryDto(
                w.Id, w.GameId, null, w.UserId,
                w.User.FirstName + " " + w.User.LastName,
                w.QueuePosition, w.IsPromoted, w.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
