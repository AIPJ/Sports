using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.Common;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Commands.AssignCommunityAdmin;

public class AssignCommunityAdminCommandHandler : IRequestHandler<AssignCommunityAdminCommand, AssignCommunityAdminResultDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IPasswordHasher _passwordHasher;

    public AssignCommunityAdminCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _passwordHasher = passwordHasher;
    }

    public async Task<AssignCommunityAdminResultDto> Handle(
        AssignCommunityAdminCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.Role != "SuperAdmin")
            throw new ForbiddenException("Only platform master can assign community admins.");

        var actorId = _currentUser.UserId ?? throw new ForbiddenException();

        if (request.AdminPassword.Length < 8)
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["adminPassword"] = ["Password must be at least 8 characters."]
            });
        }

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.CommunityId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Community), request.CommunityId);

        var adminUser = await CommunityAdminUserFactory.CreateCommunityAdminUserAsync(
            _context,
            _passwordHasher,
            _dateTime,
            request.AdminEmail,
            request.AdminPassword,
            request.AdminFirstName,
            request.AdminLastName,
            request.AdminPhoneNumber,
            actorId,
            cancellationToken);

        await CommunityAdminUserFactory.AttachAdminToCommunityAsync(
            _context, _dateTime, community, adminUser, actorId, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new AssignCommunityAdminResultDto(
            community.Id,
            community.Name,
            new CommunityAdminAccountDto(adminUser.Email, adminUser.FullName, adminUser.PhoneNumber));
    }
}
