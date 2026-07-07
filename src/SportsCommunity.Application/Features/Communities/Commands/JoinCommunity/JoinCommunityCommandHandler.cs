using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Commands.JoinCommunity;

public class JoinCommunityCommandHandler : IRequestHandler<JoinCommunityCommand, CommunityMemberDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public JoinCommunityCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<CommunityMemberDto> Handle(JoinCommunityCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.CommunityId, cancellationToken)
            ?? throw new NotFoundException(nameof(Community), request.CommunityId);

        if (community.Visibility == CommunityVisibility.InviteOnly)
            throw new ForbiddenException("This community is invite-only.");

        var alreadyMember = await _context.CommunityMembers
            .AnyAsync(m => m.CommunityId == request.CommunityId && m.UserId == userId, cancellationToken);

        if (alreadyMember)
            throw new ConflictException("You are already a member of this community.");

        var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);

        var member = new CommunityMember
        {
            CommunityId = request.CommunityId,
            UserId = userId,
            Role = CommunityRole.Member,
            JoinedAt = _dateTime.UtcNow,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(member);
        await _context.SaveChangesAsync(cancellationToken);

        return new CommunityMemberDto(
            member.Id, userId, user.FullName, user.Email,
            member.Role.ToString(), member.JoinedAt);
    }
}
