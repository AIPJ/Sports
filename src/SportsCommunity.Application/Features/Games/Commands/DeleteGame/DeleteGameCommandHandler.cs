using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Games.Commands.DeleteGame;

public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public DeleteGameCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Unit> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Game), request.Id);

        var isAdmin = await _context.CommunityMembers.AnyAsync(
            m => m.CommunityId == game.CommunityId && m.UserId == userId &&
                 m.Role == CommunityRole.Admin, cancellationToken);

        if (!isAdmin && _currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        game.IsDeleted = true;
        game.DeletedAt = _dateTime.UtcNow;
        game.DeletedBy = userId;
        game.Status = GameStatus.Cancelled;
        _context.Update(game);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
