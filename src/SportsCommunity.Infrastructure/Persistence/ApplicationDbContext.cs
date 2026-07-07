using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Entities;

namespace SportsCommunity.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService? _currentUser;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUser) : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<User> UsersSet => Set<User>();
    public DbSet<RefreshToken> RefreshTokensSet => Set<RefreshToken>();
    public DbSet<Community> CommunitiesSet => Set<Community>();
    public DbSet<CommunityMember> CommunityMembersSet => Set<CommunityMember>();
    public DbSet<Game> GamesSet => Set<Game>();
    public DbSet<EventSession> EventSessionsSet => Set<EventSession>();
    public DbSet<EventTimeSlot> EventTimeSlotsSet => Set<EventTimeSlot>();
    public DbSet<EventBatch> EventBatchesSet => Set<EventBatch>();
    public DbSet<Booking> BookingsSet => Set<Booking>();
    public DbSet<WaitlistEntry> WaitlistEntriesSet => Set<WaitlistEntry>();
    public DbSet<Payment> PaymentsSet => Set<Payment>();
    public DbSet<CommunityAdminProfile> CommunityAdminProfilesSet => Set<CommunityAdminProfile>();
    public DbSet<MemberProfile> MemberProfilesSet => Set<MemberProfile>();

    IQueryable<User> IApplicationDbContext.Users => UsersSet;
    IQueryable<RefreshToken> IApplicationDbContext.RefreshTokens => RefreshTokensSet;
    IQueryable<Community> IApplicationDbContext.Communities => CommunitiesSet;
    IQueryable<CommunityMember> IApplicationDbContext.CommunityMembers => CommunityMembersSet;
    IQueryable<Game> IApplicationDbContext.Games => GamesSet;
    IQueryable<EventSession> IApplicationDbContext.EventSessions => EventSessionsSet;
    IQueryable<EventTimeSlot> IApplicationDbContext.EventTimeSlots => EventTimeSlotsSet;
    IQueryable<EventBatch> IApplicationDbContext.EventBatches => EventBatchesSet;
    IQueryable<Booking> IApplicationDbContext.Bookings => BookingsSet;
    IQueryable<WaitlistEntry> IApplicationDbContext.WaitlistEntries => WaitlistEntriesSet;
    IQueryable<Payment> IApplicationDbContext.Payments => PaymentsSet;
    IQueryable<CommunityAdminProfile> IApplicationDbContext.CommunityAdminProfiles => CommunityAdminProfilesSet;
    IQueryable<MemberProfile> IApplicationDbContext.MemberProfiles => MemberProfilesSet;

    void IApplicationDbContext.Add<T>(T entity) => Set<T>().Add(entity);
    void IApplicationDbContext.Update<T>(T entity) => Set<T>().Update(entity);
    void IApplicationDbContext.Remove<T>(T entity) => Set<T>().Remove(entity);

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        var strategy = Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await action(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        ApplySoftDeleteFilters(modelBuilder);
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(ConfigureSoftDeleteFilter),
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, [modelBuilder]);
            }
        }
    }

    private static void ConfigureSoftDeleteFilter<T>(ModelBuilder modelBuilder) where T : BaseEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy ??= _currentUser?.UserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = _currentUser?.UserId;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
