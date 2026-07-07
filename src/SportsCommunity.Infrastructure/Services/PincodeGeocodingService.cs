using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Common.Models;

namespace SportsCommunity.Infrastructure.Services;

public class PincodeGeocodingService : IPincodeGeocodingService
{
    private static readonly Dictionary<string, GeoCoordinate> FallbackPincodes = new(StringComparer.Ordinal)
    {
        ["400001"] = new(18.9388, 72.8354),
        ["400050"] = new(19.0596, 72.8295),
        ["400051"] = new(19.0544, 72.8402),
        ["400052"] = new(19.0620, 72.8318),
        ["560001"] = new(12.9762, 77.6033),
        ["560034"] = new(12.9279, 77.6271),
        ["122001"] = new(28.4595, 77.0266),
        ["122002"] = new(28.4480, 77.0400),
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<PincodeGeocodingService> _logger;

    public PincodeGeocodingService(IHttpClientFactory httpClientFactory, ILogger<PincodeGeocodingService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<GeoCoordinate?> GeocodeIndiaPincodeAsync(string pincode, CancellationToken cancellationToken = default)
    {
        var normalized = pincode.Trim();
        if (normalized.Length != 6 || !normalized.All(char.IsDigit))
            return null;

        if (FallbackPincodes.TryGetValue(normalized, out var fallback))
            return fallback;

        try
        {
            var client = _httpClientFactory.CreateClient("PincodeGeocoder");
            var response = await client.GetFromJsonAsync<ZippopotamResponse>(
                $"in/{normalized}",
                cancellationToken);

            var place = response?.Places?.FirstOrDefault();
            if (place is null ||
                !double.TryParse(place.Latitude, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var lat) ||
                !double.TryParse(place.Longitude, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                return null;
            }

            return new GeoCoordinate(lat, lon);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Pincode geocoding failed for {Pincode}", normalized);
            return FallbackPincodes.GetValueOrDefault(normalized);
        }
    }

    private sealed class ZippopotamResponse
    {
        [JsonPropertyName("places")]
        public List<ZippopotamPlace>? Places { get; set; }
    }

    private sealed class ZippopotamPlace
    {
        [JsonPropertyName("latitude")]
        public string Latitude { get; set; } = string.Empty;

        [JsonPropertyName("longitude")]
        public string Longitude { get; set; } = string.Empty;
    }
}
