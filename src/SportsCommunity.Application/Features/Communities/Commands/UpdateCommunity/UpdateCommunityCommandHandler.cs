using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Commands.UpdateCommunity;

public class UpdateCommunityCommandHandler : IRequestHandler<UpdateCommunityCommand, CommunityDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public UpdateCommunityCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<CommunityDto> Handle(UpdateCommunityCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Community), request.Id);

        var isAdmin = await _context.CommunityMembers.AnyAsync(
            m => m.CommunityId == request.Id && m.UserId == userId &&
                 (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
            cancellationToken);

        if (!isAdmin && _currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        community.Name = request.Name;
        community.Description = request.Description;
        community.LogoUrl = request.LogoUrl;
        community.SportType = Enum.Parse<SportType>(request.SportType, true);
        community.City = request.City;
        community.Address = request.Address;
        community.Latitude = request.Latitude;
        community.Longitude = request.Longitude;
        community.Visibility = Enum.Parse<CommunityVisibility>(request.Visibility, true);
        community.UpdatedAt = _dateTime.UtcNow;
        community.UpdatedBy = userId;

        _context.Update(community);
        await _context.SaveChangesAsync(cancellationToken);

        var memberCount = await _context.CommunityMembers
            .CountAsync(m => m.CommunityId == community.Id, cancellationToken);

        return new CommunityDto(
            community.Id, community.Name, community.Description, community.LogoUrl,
            community.SportType.ToString(), community.City, community.Address,
            community.Latitude, community.Longitude, community.Visibility.ToString(),
            community.OwnerId, memberCount, community.CreatedAt);
    }
}
