using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Commands.LeaveCommunity;

public class LeaveCommunityCommandHandler : IRequestHandler<LeaveCommunityCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public LeaveCommunityCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Unit> Handle(LeaveCommunityCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var membership = await _context.CommunityMembers
            .FirstOrDefaultAsync(m => m.CommunityId == request.CommunityId && m.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("CommunityMember", request.CommunityId);

        if (membership.Role == CommunityRole.Admin)
        {
            var adminCount = await _context.CommunityMembers
                .CountAsync(m => m.CommunityId == request.CommunityId && m.Role == CommunityRole.Admin, cancellationToken);
            if (adminCount <= 1)
                throw new ConflictException("Cannot leave: you are the only admin.");
        }

        _context.Remove(membership);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
