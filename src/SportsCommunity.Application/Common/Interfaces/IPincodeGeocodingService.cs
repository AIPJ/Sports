using SportsCommunity.Application.Common.Models;

namespace SportsCommunity.Application.Common.Interfaces;

public interface IPincodeGeocodingService
{
    Task<GeoCoordinate?> GeocodeIndiaPincodeAsync(string pincode, CancellationToken cancellationToken = default);
}
