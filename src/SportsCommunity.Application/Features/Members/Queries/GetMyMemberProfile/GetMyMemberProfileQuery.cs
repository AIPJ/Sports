using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Members.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Members.Queries.GetMyMemberProfile;

public record GetMyMemberProfileQuery : IRequest<MemberProfileDto>;

public class GetMyMemberProfileQueryHandler : IRequestHandler<GetMyMemberProfileQuery, MemberProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public GetMyMemberProfileQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<MemberProfileDto> Handle(GetMyMemberProfileQuery request, CancellationToken cancellationToken)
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
                DisplayName = user.FullName,
                Email = user.Email.Contains("@otp.local") ? null : user.Email,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };
            _context.Add(profile);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return ToDto(profile, user.PhoneNumber);
    }

    public static MemberProfileDto ToDto(MemberProfile profile, string? phoneNumber)
    {
        var sports = string.IsNullOrWhiteSpace(profile.FavoriteSports)
            ? Array.Empty<string>()
            : profile.FavoriteSports.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var complete = !string.IsNullOrWhiteSpace(profile.DisplayName)
            && profile.DateOfBirth.HasValue
            && !string.IsNullOrWhiteSpace(profile.AddressLine)
            && !string.IsNullOrWhiteSpace(profile.State)
            && !string.IsNullOrWhiteSpace(profile.Country)
            && !string.IsNullOrWhiteSpace(profile.Pincode)
            && sports.Length > 0
            && profile.PlayLevel.HasValue
            && profile.Gender.HasValue
            && !string.IsNullOrWhiteSpace(profile.Email);

        return new MemberProfileDto(
            profile.Id,
            profile.UserId,
            phoneNumber,
            profile.DisplayName,
            profile.DateOfBirth,
            profile.AddressLine,
            profile.State,
            profile.Country,
            profile.Pincode,
            sports,
            profile.PlayLevel?.ToString(),
            profile.Gender?.ToString(),
            profile.Email,
            complete);
    }
}
