using MediatR;
using SportsCommunity.Application.Features.Bookings.DTOs;

namespace SportsCommunity.Application.Features.Bookings.Queries.GetMyBookings;

public record GetMyBookingsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<IReadOnlyList<BookingDto>>;
