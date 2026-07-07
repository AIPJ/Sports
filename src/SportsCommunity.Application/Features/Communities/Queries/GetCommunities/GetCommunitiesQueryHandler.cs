using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Geo;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Common.Models;
using SportsCommunity.Application.Features.Communities.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunities;

public class GetCommunitiesQueryHandler : IRequestHandler<GetCommunitiesQuery, PaginatedList<CommunityDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IMemberLocationService _memberLocation;

    public GetCommunitiesQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IMemberLocationService memberLocation)
    {
        _context = context;
        _currentUser = currentUser;
        _memberLocation = memberLocation;
    }

    public async Task<PaginatedList<CommunityDto>> Handle(GetCommunitiesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Communities.AsQueryable();

        if (_currentUser.Role != "SuperAdmin")
            query = query.Where(c => c.Visibility == CommunityVisibility.Public);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(search) ||
                c.City.ToLower().Contains(search) ||
                c.Description.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(request.SportType) &&
            Enum.TryParse<SportType>(request.SportType, true, out var sport))
            query = query.Where(c => c.SportType == sport);

        if (!string.IsNullOrWhiteSpace(request.City))
            query = query.Where(c => c.City.ToLower() == request.City.ToLower());

        var communities = await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.LogoUrl,
                SportType = c.SportType.ToString(),
                c.City,
                c.Address,
                c.Latitude,
                c.Longitude,
                Visibility = c.Visibility.ToString(),
                c.OwnerId,
                MemberCount = c.Members.Count,
                c.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var memberLocation = await _memberLocation.GetCurrentMemberLocationAsync(cancellationToken);

        var dtos = communities.Select(c =>
        {
            double? distance = null;
            if (memberLocation is not null && c.Latitude.HasValue && c.Longitude.HasValue)
            {
                distance = Math.Round(
                    GeoDistance.HaversineKm(
                        memberLocation.Latitude, memberLocation.Longitude,
                        c.Latitude.Value, c.Longitude.Value),
                    1);
            }

            return new CommunityDto(
                c.Id, c.Name, c.Description, c.LogoUrl, c.SportType, c.City, c.Address,
                c.Latitude, c.Longitude, c.Visibility, c.OwnerId, c.MemberCount, c.CreatedAt, distance);
        }).ToList();

        if (memberLocation is not null)
        {
            dtos = dtos
                .Where(d => d.DistanceKm.HasValue && d.DistanceKm <= memberLocation.RadiusKm)
                .OrderBy(d => d.DistanceKm)
                .ToList();
        }

        var page = dtos
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PaginatedList<CommunityDto>(
            page, dtos.Count, request.PageNumber, request.PageSize);
    }
}
