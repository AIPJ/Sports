namespace SportsCommunity.Application.Common.Models;

public record MemberLocation(
    double Latitude,
    double Longitude,
    string? Pincode,
    double RadiusKm);
