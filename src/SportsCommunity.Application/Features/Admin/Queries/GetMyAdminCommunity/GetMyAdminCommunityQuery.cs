using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Admin.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Admin.Queries.GetMyAdminCommunity;

public record GetMyAdminCommunityQuery : IRequest<MyAdminCommunityDto>;

public class GetMyAdminCommunityQueryHandler : IRequestHandler<GetMyAdminCommunityQuery, MyAdminCommunityDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public GetMyAdminCommunityQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<MyAdminCommunityDto> Handle(GetMyAdminCommunityQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        // Super Admins use the platform console; they are not tied to a single community.
        if (_currentUser.Role == "SuperAdmin")
            throw new ForbiddenException("Super Admins manage communities from the platform console, not the community admin panel.");

        if (_currentUser.Role != "CommunityAdmin")
            throw new ForbiddenException();

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.OwnerId == userId, cancellationToken);

        if (community is null)
        {
            var adminCommunityId = await _context.CommunityMembers
                .Where(m => m.UserId == userId &&
                            (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator))
                .Select(m => m.CommunityId)
                .FirstOrDefaultAsync(cancellationToken);

            if (adminCommunityId != Guid.Empty)
            {
                community = await _context.Communities
                    .FirstOrDefaultAsync(c => c.Id == adminCommunityId, cancellationToken);
            }
        }

        if (community is null)
            throw new NotFoundException("Community", "No community assigned to this admin.");

        var memberCount = await _context.CommunityMembers
            .CountAsync(m => m.CommunityId == community.Id, cancellationToken);

        var profile = await _context.CommunityAdminProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId && p.CommunityId == community.Id, cancellationToken);

        if (profile is null)
        {
            var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);
            profile = new CommunityAdminProfile
            {
                UserId = userId,
                CommunityId = community.Id,
                DisplayName = user.FullName,
                ContactEmail = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = community.Address,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };
            _context.Add(profile);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return new MyAdminCommunityDto(
            community.Id,
            community.Name,
            community.SportType.ToString(),
            community.City,
            community.Address,
            memberCount,
            ToProfileDto(profile));
    }

    internal static CommunityAdminProfileDto ToProfileDto(CommunityAdminProfile p) =>
        new(p.Id, p.UserId, p.CommunityId, p.DisplayName, p.Address,
            p.InstagramUrl, p.FacebookUrl, p.PhoneNumber, p.ContactEmail,
            p.AadhaarImageUrl, p.PanImageUrl);
}
