using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Admin.Common;

public static class CommunityAdminScope
{
    public static async Task<Guid> GetManagedCommunityIdAsync(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new ForbiddenException();

        // Super Admins operate on the platform console and are not scoped to a single
        // community. Silently returning "the first community" here surfaced another
        // community's games/bookings in the admin panel, so it is explicitly rejected.
        if (currentUser.Role == "SuperAdmin")
            throw new ForbiddenException("Super Admins manage communities from the platform console, not the community admin panel.");

        if (currentUser.Role != "CommunityAdmin")
            throw new ForbiddenException();

        var community = await ResolveCommunityAdminCommunityAsync(context, userId, cancellationToken);
        if (community is null)
            throw new NotFoundException("Community", "No community assigned to this admin.");

        return community.Id;
    }

    private static async Task<Community?> ResolveCommunityAdminCommunityAsync(
        IApplicationDbContext context,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var owned = await context.Communities
            .FirstOrDefaultAsync(c => c.OwnerId == userId, cancellationToken);

        if (owned is not null)
            return owned;

        var adminCommunityId = await context.CommunityMembers
            .Where(m => m.UserId == userId &&
                        (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator))
            .Select(m => m.CommunityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (adminCommunityId == Guid.Empty)
            return null;

        return await context.Communities
            .FirstOrDefaultAsync(c => c.Id == adminCommunityId, cancellationToken);
    }
}
