using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Geo;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Common.Models;

namespace SportsCommunity.Infrastructure.Services;

public class MemberLocationService : IMemberLocationService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IPincodeGeocodingService _geocoding;
    private readonly IDateTimeProvider _dateTime;

    public MemberLocationService(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IPincodeGeocodingService geocoding,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _geocoding = geocoding;
        _dateTime = dateTime;
    }

    public async Task<MemberLocation?> GetCurrentMemberLocationAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUser.Role != "Member" || !_currentUser.UserId.HasValue)
            return null;

        var userId = _currentUser.UserId.Value;
        var profile = await _context.MemberProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile is null || string.IsNullOrWhiteSpace(profile.Pincode))
            return null;

        if (!profile.Latitude.HasValue || !profile.Longitude.HasValue)
        {
            var geo = await _geocoding.GeocodeIndiaPincodeAsync(profile.Pincode, cancellationToken);
            if (geo is null)
                return null;

            profile.Latitude = geo.Latitude;
            profile.Longitude = geo.Longitude;
            profile.UpdatedAt = _dateTime.UtcNow;
            profile.UpdatedBy = userId;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return new MemberLocation(
            profile.Latitude!.Value,
            profile.Longitude!.Value,
            profile.Pincode,
            GeoDistance.DefaultRadiusKm);
    }
}
