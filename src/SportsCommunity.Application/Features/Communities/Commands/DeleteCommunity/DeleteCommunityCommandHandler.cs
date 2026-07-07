using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Commands.DeleteCommunity;

public class DeleteCommunityCommandHandler : IRequestHandler<DeleteCommunityCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public DeleteCommunityCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Unit> Handle(DeleteCommunityCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Community), request.Id);

        var isAdmin = community.OwnerId == userId ||
            await _context.CommunityMembers.AnyAsync(
                m => m.CommunityId == request.Id && m.UserId == userId && m.Role == CommunityRole.Admin,
                cancellationToken);

        if (!isAdmin && _currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        community.IsDeleted = true;
        community.DeletedAt = _dateTime.UtcNow;
        community.DeletedBy = userId;
        _context.Update(community);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
