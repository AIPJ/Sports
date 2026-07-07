using SportsCommunity.Domain.Entities;

namespace SportsCommunity.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<RefreshToken> RefreshTokens { get; }
    IQueryable<Community> Communities { get; }
    IQueryable<CommunityMember> CommunityMembers { get; }
    IQueryable<Game> Games { get; }
    IQueryable<EventSession> EventSessions { get; }
    IQueryable<EventTimeSlot> EventTimeSlots { get; }
    IQueryable<EventBatch> EventBatches { get; }
    IQueryable<Booking> Bookings { get; }
    IQueryable<WaitlistEntry> WaitlistEntries { get; }
    IQueryable<Payment> Payments { get; }
    IQueryable<CommunityAdminProfile> CommunityAdminProfiles { get; }
    IQueryable<MemberProfile> MemberProfiles { get; }

    void Add<T>(T entity) where T : class;
    void Update<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);
}
