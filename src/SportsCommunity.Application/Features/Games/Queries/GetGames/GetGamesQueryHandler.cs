using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Geo;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Common.Models;
using SportsCommunity.Application.Features.Games.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Games.Queries.GetGames;

public class GetGamesQueryHandler : IRequestHandler<GetGamesQuery, PaginatedList<GameDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMemberLocationService _memberLocation;

    public GetGamesQueryHandler(IApplicationDbContext context, IMemberLocationService memberLocation)
    {
        _context = context;
        _memberLocation = memberLocation;
    }

    public async Task<PaginatedList<GameDto>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
    {
        var memberLocation = await _memberLocation.GetCurrentMemberLocationAsync(cancellationToken);

        var latitude = request.Latitude ?? memberLocation?.Latitude;
        var longitude = request.Longitude ?? memberLocation?.Longitude;
        var maxDistanceKm = request.MaxDistanceKm ?? memberLocation?.RadiusKm;

        var query = _context.Games
            .Where(g => g.Status == GameStatus.Open || g.Status == GameStatus.Full);

        if (!string.IsNullOrWhiteSpace(request.SportType) &&
            Enum.TryParse<SportType>(request.SportType, true, out var sport))
            query = query.Where(g => g.Community.SportType == sport);

        if (!string.IsNullOrWhiteSpace(request.City))
            query = query.Where(g => g.Community.City.ToLower() == request.City.ToLower());

        if (request.Date.HasValue)
            query = query.Where(g => g.GameDate == request.Date.Value);

        var games = await query
            .OrderBy(g => g.GameDate)
            .ThenBy(g => g.StartTime)
            .Select(g => new
            {
                g.Id,
                g.CommunityId,
                CommunityName = g.Community.Name,
                g.Title,
                g.Description,
                g.Venue,
                City = g.Community.City,
                SportType = g.Community.SportType.ToString(),
                g.GameDate,
                g.StartTime,
                g.EndTime,
                g.PricePerPlayer,
                g.TotalSlots,
                g.AvailableSlots,
                Status = g.Status.ToString(),
                g.Community.Latitude,
                g.Community.Longitude
            })
            .ToListAsync(cancellationToken);

        var dtos = games.Select(g =>
        {
            double? distance = null;
            if (latitude.HasValue && longitude.HasValue &&
                g.Latitude.HasValue && g.Longitude.HasValue)
            {
                distance = Math.Round(
                    GeoDistance.HaversineKm(
                        latitude.Value, longitude.Value,
                        g.Latitude.Value, g.Longitude.Value),
                    1);
            }

            return new GameDto(
                g.Id, g.CommunityId, g.CommunityName, g.Title, g.Description,
                g.Venue, g.City, g.SportType, g.GameDate, g.StartTime, g.EndTime,
                g.PricePerPlayer, g.TotalSlots, g.AvailableSlots, g.Status, distance);
        }).ToList();

        if (maxDistanceKm.HasValue && latitude.HasValue && memberLocation is not null)
        {
            dtos = dtos
                .Where(d => d.DistanceKm.HasValue && d.DistanceKm <= maxDistanceKm)
                .OrderBy(d => d.DistanceKm)
                .ToList();
        }

        var page = dtos
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PaginatedList<GameDto>(
            page, dtos.Count, request.PageNumber, request.PageSize);
    }
}
