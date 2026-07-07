using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Members.DTOs;
using SportsCommunity.Application.Features.Members.Queries.GetMyMemberProfile;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Members.Commands.UpdateMemberProfile;

public record UpdateMemberProfileCommand(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? AddressLine,
    string? State,
    string? Country,
    string? Pincode,
    IList<string>? FavoriteSports,
    string? PlayLevel,
    string? Gender,
    string? Email) : IRequest<MemberProfileDto>;

public class UpdateMemberProfileCommandHandler : IRequestHandler<UpdateMemberProfileCommand, MemberProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IPincodeGeocodingService _geocoding;

    public UpdateMemberProfileCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        IPincodeGeocodingService geocoding)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _geocoding = geocoding;
    }

    public async Task<MemberProfileDto> Handle(UpdateMemberProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);
        var profile = await _context.MemberProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile is null)
        {
            profile = new MemberProfile
            {
                UserId = userId,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };
            _context.Add(profile);
        }

        var normalizedEmail = request.Email?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(normalizedEmail))
        {
            var emailTaken = await _context.Users
                .AnyAsync(u => u.Email == normalizedEmail && u.Id != userId, cancellationToken);
            if (emailTaken)
            {
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["email"] = ["This email is already registered to another account. Please use a different email."]
                });
            }
        }

        profile.DisplayName = request.DisplayName.Trim();
        profile.DateOfBirth = request.DateOfBirth;
        profile.AddressLine = request.AddressLine?.Trim();
        profile.State = request.State?.Trim();
        profile.Country = request.Country?.Trim();
        profile.Pincode = request.Pincode?.Trim();
        if (!string.IsNullOrWhiteSpace(profile.Pincode))
        {
            var geo = await _geocoding.GeocodeIndiaPincodeAsync(profile.Pincode, cancellationToken);
            if (geo is not null)
            {
                profile.Latitude = geo.Latitude;
                profile.Longitude = geo.Longitude;
            }
            else
            {
                profile.Latitude = null;
                profile.Longitude = null;
            }
        }
        else
        {
            profile.Latitude = null;
            profile.Longitude = null;
        }

        profile.FavoriteSports = request.FavoriteSports is { Count: > 0 }
            ? string.Join(",", request.FavoriteSports.Select(s => s.Trim()).Where(s => s.Length > 0))
            : null;
        profile.PlayLevel = Enum.Parse<PlayLevel>(request.PlayLevel!, true);
        profile.Gender = Enum.Parse<Gender>(request.Gender!, true);
        profile.Email = normalizedEmail;
        profile.UpdatedAt = _dateTime.UtcNow;
        profile.UpdatedBy = userId;

        var nameParts = profile.DisplayName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        user.FirstName = nameParts[0];
        user.LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
        if (!string.IsNullOrWhiteSpace(normalizedEmail))
            user.Email = normalizedEmail;

        await _context.SaveChangesAsync(cancellationToken);

        return GetMyMemberProfileQueryHandler.ToDto(profile, user.PhoneNumber);
    }
}
