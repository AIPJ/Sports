using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Admin.DTOs;
using SportsCommunity.Application.Features.Admin.Queries.GetMyAdminCommunity;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Admin.Commands.UploadKycDocument;

public record UploadKycDocumentCommand(string DocumentType, Stream FileStream, string FileName) : IRequest<CommunityAdminProfileDto>;

public class UploadKycDocumentCommandHandler : IRequestHandler<UploadKycDocumentCommand, CommunityAdminProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IFileStorageService _fileStorage;

    public UploadKycDocumentCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _fileStorage = fileStorage;
    }

    public async Task<CommunityAdminProfileDto> Handle(UploadKycDocumentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        if (_currentUser.Role != "CommunityAdmin")
            throw new ForbiddenException();

        var docType = request.DocumentType.ToLowerInvariant();
        if (docType is not ("aadhaar" or "pan"))
            throw new ConflictException("Document type must be 'aadhaar' or 'pan'.");

        var communityId = await ResolveCommunityIdAsync(userId, cancellationToken);
        var profile = await _context.CommunityAdminProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId && p.CommunityId == communityId, cancellationToken)
            ?? throw new NotFoundException("CommunityAdminProfile", userId);

        var url = await _fileStorage.SaveKycDocumentAsync(userId, docType, request.FileStream, request.FileName, cancellationToken);

        if (docType == "aadhaar")
            profile.AadhaarImageUrl = url;
        else
            profile.PanImageUrl = url;

        profile.UpdatedAt = _dateTime.UtcNow;
        profile.UpdatedBy = userId;
        _context.Update(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return GetMyAdminCommunityQueryHandler.ToProfileDto(profile);
    }

    private async Task<Guid> ResolveCommunityIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var owned = await _context.Communities
            .Where(c => c.OwnerId == userId)
            .Select(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (owned != Guid.Empty)
            return owned;

        var memberAdmin = await _context.CommunityMembers
            .Where(m => m.UserId == userId &&
                        (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator))
            .Select(m => m.CommunityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (memberAdmin == Guid.Empty)
            throw new NotFoundException("Community", "No community assigned.");

        return memberAdmin;
    }
}
