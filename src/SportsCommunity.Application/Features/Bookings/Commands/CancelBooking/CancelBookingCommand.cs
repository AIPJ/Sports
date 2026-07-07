using MediatR;

namespace SportsCommunity.Application.Features.Bookings.Commands.CancelBooking;

public record CancelBookingCommand(Guid BookingId) : IRequest<Unit>;
