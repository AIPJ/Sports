using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunityPlatformDetail;

public record GetCommunityPlatformDetailQuery(Guid CommunityId) : IRequest<CommunityPlatformDetailDto>;

public record CommunityPlatformDetailDto(
    CommunityDto Community,
    CommunityAdminAccountDto? AdminAccount);

public class GetCommunityPlatformDetailQueryHandler
    : IRequestHandler<GetCommunityPlatformDetailQuery, CommunityPlatformDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCommunityPlatformDetailQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommunityPlatformDetailDto> Handle(
        GetCommunityPlatformDetailQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        var community = await _context.Communities
            .Where(c => c.Id == request.CommunityId)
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
                c.CreatedAt,
                OwnerEmail = c.Owner.Email,
                OwnerFirstName = c.Owner.FirstName,
                OwnerLastName = c.Owner.LastName,
                OwnerPhone = c.Owner.PhoneNumber,
                OwnerRole = c.Owner.Role.ToString()
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Community), request.CommunityId);

        var communityDto = new CommunityDto(
            community.Id,
            community.Name,
            community.Description,
            community.LogoUrl,
            community.SportType,
            community.City,
            community.Address,
            community.Latitude,
            community.Longitude,
            community.Visibility,
            community.OwnerId,
            community.MemberCount,
            community.CreatedAt);

        CommunityAdminAccountDto? adminAccount = community.OwnerRole == "CommunityAdmin"
            ? new CommunityAdminAccountDto(
                community.OwnerEmail,
                $"{community.OwnerFirstName} {community.OwnerLastName}".Trim(),
                community.OwnerPhone)
            : null;

        return new CommunityPlatformDetailDto(communityDto, adminAccount);
    }
}
