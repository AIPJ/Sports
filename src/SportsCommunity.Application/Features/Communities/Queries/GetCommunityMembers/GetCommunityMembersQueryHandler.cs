using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunityMembers;

public class GetCommunityMembersQueryHandler
    : IRequestHandler<GetCommunityMembersQuery, IReadOnlyList<CommunityMemberDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCommunityMembersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CommunityMemberDto>> Handle(
        GetCommunityMembersQuery request, CancellationToken cancellationToken)
    {
        var exists = await _context.Communities.AnyAsync(c => c.Id == request.CommunityId, cancellationToken);
        if (!exists)
            throw new NotFoundException(nameof(Domain.Entities.Community), request.CommunityId);

        return await _context.CommunityMembers
            .Where(m => m.CommunityId == request.CommunityId)
            .OrderBy(m => m.JoinedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => new CommunityMemberDto(
                m.Id, m.UserId, m.User.FirstName + " " + m.User.LastName,
                m.User.Email, m.Role.ToString(), m.JoinedAt))
            .ToListAsync(cancellationToken);
    }
}
