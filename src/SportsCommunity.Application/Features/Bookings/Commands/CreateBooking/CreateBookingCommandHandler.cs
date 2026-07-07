using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Bookings.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Bookings.Commands.CreateBooking;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public CreateBookingCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        Booking? booking = null;
        Game? game = null;

        await _context.ExecuteInTransactionAsync(async ct =>
        {
            game = await _context.Games
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == request.GameId, ct)
                ?? throw new NotFoundException(nameof(Game), request.GameId);

            if (game.Status != GameStatus.Open || game.AvailableSlots <= 0)
                throw new ConflictException("Game is full. Join the waitlist instead.");

            var existing = await _context.Bookings.AnyAsync(
                b => b.GameId == request.GameId && b.UserId == userId &&
                     (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending),
                ct);

            if (existing)
                throw new ConflictException("You already have a booking for this game.");

            // Atomic, race-safe slot claim. The WHERE AvailableSlots > 0 guard plus the
            // row write-lock guarantees the counter can never go negative and two
            // concurrent bookings can never claim the same last slot.
            var affected = await _context.Games
                .Where(g => g.Id == request.GameId &&
                            g.Status == GameStatus.Open &&
                            g.AvailableSlots > 0)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(g => g.AvailableSlots, g => g.AvailableSlots - 1), ct);

            if (affected == 0)
                throw new ConflictException("Game is full. Join the waitlist instead.");

            // Close the game if that was the final slot.
            await _context.Games
                .Where(g => g.Id == request.GameId && g.AvailableSlots <= 0)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(g => g.Status, GameStatus.Full), ct);

            booking = new Booking
            {
                GameId = request.GameId,
                UserId = userId,
                Amount = game.PricePerPlayer,
                Status = BookingStatus.Pending,
                BookingDate = _dateTime.UtcNow,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };

            _context.Add(booking);
            await _context.SaveChangesAsync(ct);
        }, cancellationToken);

        return new BookingDto(
            booking!.Id, game!.Id, null, game.Title, game.GameDate, game.StartTime,
            game.Venue, userId, booking.Status.ToString(),
            booking.Amount, booking.BookingDate);
    }
}
