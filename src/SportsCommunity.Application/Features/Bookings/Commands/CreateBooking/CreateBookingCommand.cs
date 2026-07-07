using MediatR;
using SportsCommunity.Application.Features.Bookings.DTOs;

namespace SportsCommunity.Application.Features.Bookings.Commands.CreateBooking;

public record CreateBookingCommand(Guid GameId) : IRequest<BookingDto>;
