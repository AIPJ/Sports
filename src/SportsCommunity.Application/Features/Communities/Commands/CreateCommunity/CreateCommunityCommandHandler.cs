using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Communities.Common;
using SportsCommunity.Application.Features.Communities.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Communities.Commands.CreateCommunity;

public class CreateCommunityCommandHandler : IRequestHandler<CreateCommunityCommand, CreateCommunityResultDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IPasswordHasher _passwordHasher;

    public CreateCommunityCommandHandler(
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

    public async Task<CreateCommunityResultDto> Handle(CreateCommunityCommand request, CancellationToken cancellationToken)
    {
        var actorId = _currentUser.UserId ?? throw new ForbiddenException();

        if (_currentUser.Role != "SuperAdmin")
            throw new ForbiddenException("Only the platform (Super Admin) can create communities.");

        if (string.IsNullOrWhiteSpace(request.AdminEmail) ||
            string.IsNullOrWhiteSpace(request.AdminPassword) ||
            string.IsNullOrWhiteSpace(request.AdminFirstName))
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["admin"] = ["Community admin email, password, and first name are required when creating a community."]
            });
        }

        if (request.AdminPassword.Length < 8)
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["adminPassword"] = ["Password must be at least 8 characters."]
            });
        }

        var ownerUser = await CommunityAdminUserFactory.CreateCommunityAdminUserAsync(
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

        var adminAccount = new CommunityAdminAccountDto(
            ownerUser.Email,
            ownerUser.FullName,
            ownerUser.PhoneNumber);

        var community = new Community
        {
            Name = request.Name,
            Description = request.Description,
            LogoUrl = request.LogoUrl,
            SportType = Enum.Parse<SportType>(request.SportType, true),
            City = request.City,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Visibility = Enum.Parse<CommunityVisibility>(request.Visibility, true),
            OwnerId = ownerUser.Id,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = actorId
        };

        _context.Add(community);
        await _context.SaveChangesAsync(cancellationToken);

        await CommunityAdminUserFactory.AttachAdminToCommunityAsync(
            _context, _dateTime, community, ownerUser, actorId, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var communityDto = new CommunityDto(
            community.Id,
            community.Name,
            community.Description,
            community.LogoUrl,
            community.SportType.ToString(),
            community.City,
            community.Address,
            community.Latitude,
            community.Longitude,
            community.Visibility.ToString(),
            community.OwnerId,
            1,
            community.CreatedAt);

        return new CreateCommunityResultDto(communityDto, adminAccount);
    }
}
