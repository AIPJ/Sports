using MediatR;
using SportsCommunity.Application.Features.Bookings.DTOs;

namespace SportsCommunity.Application.Features.Bookings.Commands.CreateBatchBooking;

public record CreateBatchBookingCommand(Guid EventBatchId) : IRequest<BookingDto>;
