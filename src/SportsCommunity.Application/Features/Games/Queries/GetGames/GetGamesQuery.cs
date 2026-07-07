using MediatR;
using SportsCommunity.Application.Common.Models;
using SportsCommunity.Application.Features.Games.DTOs;

namespace SportsCommunity.Application.Features.Games.Queries.GetGames;

public record GetGamesQuery(
    string? SportType = null,
    string? City = null,
    DateOnly? Date = null,
    double? Latitude = null,
    double? Longitude = null,
    double? MaxDistanceKm = null,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PaginatedList<GameDto>>;
