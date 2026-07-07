using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunityById;

public class GetCommunityByIdQueryHandler : IRequestHandler<GetCommunityByIdQuery, CommunityDto>
{
    private readonly IApplicationDbContext _context;

    public GetCommunityByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CommunityDto> Handle(GetCommunityByIdQuery request, CancellationToken cancellationToken)
    {
        var community = await _context.Communities
            .Where(c => c.Id == request.Id)
            .Select(c => new CommunityDto(
                c.Id,
                c.Name,
                c.Description,
                c.LogoUrl,
                c.SportType.ToString(),
                c.City,
                c.Address,
                c.Latitude,
                c.Longitude,
                c.Visibility.ToString(),
                c.OwnerId,
                c.Members.Count,
                c.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Community), request.Id);

        return community;
    }
}
