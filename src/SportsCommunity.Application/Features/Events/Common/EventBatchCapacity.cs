using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Common;

public static class EventBatchCapacity
{
    /// <summary>
    /// How long an unpaid (Pending) booking holds a slot before it is
    /// considered expired and no longer counts toward capacity.
    /// </summary>
    public static readonly TimeSpan PendingHold = TimeSpan.FromMinutes(15);

    private static readonly BookingStatus[] SettledStatuses =
        [BookingStatus.Confirmed, BookingStatus.Waitlisted];

    /// <summary>
    /// Counts bookings that currently occupy a slot: confirmed/waitlisted bookings
    /// plus pending bookings whose hold window has not yet expired. Expired pending
    /// bookings are ignored so abandoned checkouts do not block the batch.
    /// </summary>
    public static async Task<int> GetActiveCountAsync(
        IApplicationDbContext context,
        Guid batchId,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var pendingCutoff = utcNow - PendingHold;

        return await context.Bookings.CountAsync(
            b => b.EventBatchId == batchId &&
                 (SettledStatuses.Contains(b.Status) ||
                  (b.Status == BookingStatus.Pending && b.CreatedAt > pendingCutoff)),
            cancellationToken);
    }

    public static async Task<int> GetWaitlistCountAsync(
        IApplicationDbContext context,
        Guid batchId,
        CancellationToken cancellationToken)
        => await context.WaitlistEntries.CountAsync(
            w => w.EventBatchId == batchId && w.Status == WaitlistStatus.Waiting,
            cancellationToken);

    public static void RefreshBatchStatus(EventBatch batch, int confirmedCount)
    {
        if (batch.Status is EventBatchStatus.Cancelled or EventBatchStatus.Closed)
            return;

        batch.Status = confirmedCount >= batch.MaxSlots
            ? EventBatchStatus.Full
            : EventBatchStatus.Open;
    }

    public static bool IsBookingWindowOpen(EventBatch batch, DateTime utcNow)
    {
        if (batch.BookingOpenAt.HasValue && utcNow < batch.BookingOpenAt.Value)
            return false;
        if (batch.BookingCloseAt.HasValue && utcNow > batch.BookingCloseAt.Value)
            return false;
        return true;
    }
}
