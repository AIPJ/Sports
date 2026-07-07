using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Common;

public static class EventAuthorization
{
    public static async Task EnsureCommunityAdminAsync(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        Guid communityId,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new ForbiddenException();

        if (currentUser.Role == "SuperAdmin")
            return;

        if (currentUser.Role == "CommunityAdmin")
        {
            var isOwner = await context.Communities.AnyAsync(
                c => c.Id == communityId && c.OwnerId == userId, cancellationToken);

            var isCommunityAdmin = await context.CommunityMembers.AnyAsync(
                m => m.CommunityId == communityId && m.UserId == userId &&
                     (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
                cancellationToken);

            if (!isOwner && !isCommunityAdmin)
                throw new ForbiddenException("You can only manage your own community.");

            return;
        }

        var isAdmin = await context.CommunityMembers.AnyAsync(
            m => m.CommunityId == communityId && m.UserId == userId &&
                 (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
            cancellationToken);

        if (!isAdmin)
            throw new ForbiddenException();
    }

    public static async Task<Guid> GetCommunityIdForEventAsync(
        IApplicationDbContext context,
        Guid eventSessionId,
        CancellationToken cancellationToken)
    {
        var communityId = await context.EventSessions
            .Where(e => e.Id == eventSessionId)
            .Select(e => e.CommunityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (communityId == Guid.Empty)
            throw new NotFoundException("EventSession", eventSessionId);

        return communityId;
    }

    public static async Task<Guid> GetCommunityIdForTimeSlotAsync(
        IApplicationDbContext context,
        Guid timeSlotId,
        CancellationToken cancellationToken)
    {
        var communityId = await context.EventTimeSlots
            .Where(t => t.Id == timeSlotId)
            .Select(t => t.EventSession.CommunityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (communityId == Guid.Empty)
            throw new NotFoundException("EventTimeSlot", timeSlotId);

        return communityId;
    }

    public static async Task<Guid> GetCommunityIdForBatchAsync(
        IApplicationDbContext context,
        Guid batchId,
        CancellationToken cancellationToken)
    {
        var communityId = await context.EventBatches
            .Where(b => b.Id == batchId)
            .Select(b => b.EventTimeSlot.EventSession.CommunityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (communityId == Guid.Empty)
            throw new NotFoundException("EventBatch", batchId);

        return communityId;
    }
}
