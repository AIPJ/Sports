using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Games.DTOs;

namespace SportsCommunity.Application.Features.Games.Queries.GetGameById;

public class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameDto>
{
    private readonly IApplicationDbContext _context;

    public GetGameByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<GameDto> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
    {
        var game = await _context.Games
            .Where(g => g.Id == request.Id)
            .Select(g => new GameDto(
                g.Id, g.CommunityId, g.Community.Name, g.Title, g.Description,
                g.Venue, g.Community.City, g.Community.SportType.ToString(),
                g.GameDate, g.StartTime, g.EndTime, g.PricePerPlayer,
                g.TotalSlots, g.AvailableSlots, g.Status.ToString()))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Game), request.Id);

        return game;
    }
}
