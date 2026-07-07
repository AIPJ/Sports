using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Admin.DTOs;
using SportsCommunity.Application.Features.Admin.Queries.GetMyAdminCommunity;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Admin.Commands.UpdateAdminProfile;

public record UpdateAdminProfileCommand(
    string DisplayName,
    string? Address,
    string? InstagramUrl,
    string? FacebookUrl,
    string? PhoneNumber,
    string? ContactEmail) : IRequest<CommunityAdminProfileDto>;

public class UpdateAdminProfileCommandValidator : AbstractValidator<UpdateAdminProfileCommand>
{
    public UpdateAdminProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PhoneNumber).MaximumLength(20);
        RuleFor(x => x.ContactEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.ContactEmail));
    }
}

public class UpdateAdminProfileCommandHandler : IRequestHandler<UpdateAdminProfileCommand, CommunityAdminProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public UpdateAdminProfileCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<CommunityAdminProfileDto> Handle(UpdateAdminProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        if (_currentUser.Role != "CommunityAdmin")
            throw new ForbiddenException("Only community admins can update this profile.");

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.OwnerId == userId, cancellationToken);

        if (community is null)
        {
            var communityId = await _context.CommunityMembers
                .Where(m => m.UserId == userId &&
                            (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator))
                .Select(m => m.CommunityId)
                .FirstOrDefaultAsync(cancellationToken);

            if (communityId == Guid.Empty)
                throw new NotFoundException("Community", "No community assigned.");

            community = await _context.Communities.FirstAsync(c => c.Id == communityId, cancellationToken);
        }

        await EventAuthorization.EnsureCommunityAdminAsync(_context, _currentUser, community.Id, cancellationToken);

        var profile = await _context.CommunityAdminProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId && p.CommunityId == community.Id, cancellationToken)
            ?? throw new NotFoundException("CommunityAdminProfile", userId);

        profile.DisplayName = request.DisplayName;
        profile.Address = request.Address;
        profile.InstagramUrl = request.InstagramUrl;
        profile.FacebookUrl = request.FacebookUrl;
        profile.PhoneNumber = request.PhoneNumber;
        profile.ContactEmail = request.ContactEmail;
        profile.UpdatedAt = _dateTime.UtcNow;
        profile.UpdatedBy = userId;

        _context.Update(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return GetMyAdminCommunityQueryHandler.ToProfileDto(profile);
    }
}
