using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsCommunity.Domain.Entities;

namespace SportsCommunity.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.PhoneNumber).IsUnique().HasFilter("\"PhoneNumber\" IS NOT NULL");
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);
        builder.Property(u => u.PasswordHash).HasMaxLength(500);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(50);
        builder.Property(u => u.PasswordResetEmailOtp).HasMaxLength(10);
        builder.Property(u => u.PasswordResetPhoneOtp).HasMaxLength(10);
        builder.Property(u => u.PasswordResetToken).HasMaxLength(100);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(t => t.Id);
        builder.HasIndex(t => t.Token).IsUnique();
        builder.HasOne(t => t.User).WithMany(u => u.RefreshTokens).HasForeignKey(t => t.UserId);
    }
}

public class CommunityConfiguration : IEntityTypeConfiguration<Community>
{
    public void Configure(EntityTypeBuilder<Community> builder)
    {
        builder.ToTable("communities");
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => c.City);
        builder.HasIndex(c => c.SportType);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.City).HasMaxLength(100).IsRequired();
        builder.Property(c => c.SportType).HasConversion<string>().HasMaxLength(50);
        builder.Property(c => c.Visibility).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(c => c.Owner).WithMany().HasForeignKey(c => c.OwnerId);
    }
}

public class CommunityMemberConfiguration : IEntityTypeConfiguration<CommunityMember>
{
    public void Configure(EntityTypeBuilder<CommunityMember> builder)
    {
        builder.ToTable("community_members");
        builder.HasKey(m => m.Id);
        builder.HasIndex(m => new { m.CommunityId, m.UserId }).IsUnique();
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(m => m.Community).WithMany(c => c.Members).HasForeignKey(m => m.CommunityId);
        builder.HasOne(m => m.User).WithMany(u => u.CommunityMemberships).HasForeignKey(m => m.UserId);
    }
}

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");
        builder.HasKey(g => g.Id);
        builder.HasIndex(g => g.GameDate);
        builder.HasIndex(g => new { g.CommunityId, g.GameDate });
        builder.Property(g => g.Title).HasMaxLength(200).IsRequired();
        builder.Property(g => g.Venue).HasMaxLength(300).IsRequired();
        builder.Property(g => g.PricePerPlayer).HasPrecision(10, 2);
        builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(g => g.Community).WithMany(c => c.Games).HasForeignKey(g => g.CommunityId);
    }
}

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.UserId);
        builder.HasIndex(b => new { b.GameId, b.UserId });
        builder.HasIndex(b => new { b.EventBatchId, b.UserId });
        builder.Property(b => b.Amount).HasPrecision(10, 2);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(b => b.Game).WithMany(g => g.Bookings).HasForeignKey(b => b.GameId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.EventBatch).WithMany(e => e.Bookings).HasForeignKey(b => b.EventBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.User).WithMany(u => u.Bookings).HasForeignKey(b => b.UserId);
        builder.HasOne(b => b.Payment).WithOne(p => p.Booking).HasForeignKey<Payment>(p => p.BookingId);
    }
}

public class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
{
    public void Configure(EntityTypeBuilder<WaitlistEntry> builder)
    {
        builder.ToTable("waitlists");
        builder.HasKey(w => w.Id);
        builder.HasIndex(w => new { w.GameId, w.UserId });
        builder.HasIndex(w => new { w.GameId, w.QueuePosition });
        builder.HasIndex(w => new { w.EventBatchId, w.UserId });
        builder.HasIndex(w => new { w.EventBatchId, w.QueuePosition });
        builder.Property(w => w.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(w => w.Game).WithMany(g => g.WaitlistEntries).HasForeignKey(w => w.GameId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(w => w.EventBatch).WithMany(e => e.WaitlistEntries).HasForeignKey(w => w.EventBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(w => w.User).WithMany(u => u.WaitlistEntries).HasForeignKey(w => w.UserId);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.RazorpayOrderId);
        builder.Property(p => p.Amount).HasPrecision(10, 2);
        builder.Property(p => p.Currency).HasMaxLength(10);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.Gateway).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.PaymentSessionId).HasMaxLength(200);
    }
}

public class CommunityAdminProfileConfiguration : IEntityTypeConfiguration<CommunityAdminProfile>
{
    public void Configure(EntityTypeBuilder<CommunityAdminProfile> builder)
    {
        builder.ToTable("community_admin_profiles");
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.UserId).IsUnique();
        builder.HasIndex(p => new { p.UserId, p.CommunityId }).IsUnique();
        builder.Property(p => p.DisplayName).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Address).HasMaxLength(500);
        builder.Property(p => p.InstagramUrl).HasMaxLength(300);
        builder.Property(p => p.FacebookUrl).HasMaxLength(300);
        builder.Property(p => p.PhoneNumber).HasMaxLength(20);
        builder.Property(p => p.ContactEmail).HasMaxLength(256);
        builder.Property(p => p.AadhaarImageUrl).HasMaxLength(500);
        builder.Property(p => p.PanImageUrl).HasMaxLength(500);
        builder.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);
        builder.HasOne(p => p.Community).WithMany().HasForeignKey(p => p.CommunityId);
    }
}

public class MemberProfileConfiguration : IEntityTypeConfiguration<MemberProfile>
{
    public void Configure(EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ToTable("member_profiles");
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.UserId).IsUnique();
        builder.Property(p => p.DisplayName).HasMaxLength(150);
        builder.Property(p => p.AddressLine).HasMaxLength(500);
        builder.Property(p => p.State).HasMaxLength(100);
        builder.Property(p => p.Country).HasMaxLength(100);
        builder.Property(p => p.Pincode).HasMaxLength(20);
        builder.Property(p => p.Latitude);
        builder.Property(p => p.Longitude);
        builder.Property(p => p.FavoriteSports).HasMaxLength(500);
        builder.Property(p => p.Email).HasMaxLength(256);
        builder.Property(p => p.PlayLevel).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);
    }
}

public class EventSessionConfiguration : IEntityTypeConfiguration<EventSession>
{
    public void Configure(EntityTypeBuilder<EventSession> builder)
    {
        builder.ToTable("event_sessions");
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.EventDate);
        builder.HasIndex(e => new { e.CommunityId, e.EventDate });
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.VenueName).HasMaxLength(300).IsRequired();
        builder.Property(e => e.VenueAddress).HasMaxLength(500);
        builder.Property(e => e.City).HasMaxLength(100).IsRequired();
        builder.Property(e => e.SportType).HasConversion<string>().HasMaxLength(50);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(e => e.Visibility).HasConversion<string>().HasMaxLength(50);
        builder.HasOne(e => e.Community).WithMany(c => c.EventSessions).HasForeignKey(e => e.CommunityId);
    }
}

public class EventTimeSlotConfiguration : IEntityTypeConfiguration<EventTimeSlot>
{
    public void Configure(EntityTypeBuilder<EventTimeSlot> builder)
    {
        builder.ToTable("event_time_slots");
        builder.HasKey(t => t.Id);
        builder.HasIndex(t => new { t.EventSessionId, t.DisplayOrder });
        builder.HasOne(t => t.EventSession).WithMany(e => e.TimeSlots).HasForeignKey(t => t.EventSessionId);
    }
}

public class EventBatchConfiguration : IEntityTypeConfiguration<EventBatch>
{
    public void Configure(EntityTypeBuilder<EventBatch> builder)
    {
        builder.ToTable("event_batches");
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => new { b.EventTimeSlotId, b.DisplayOrder });
        builder.Property(b => b.BatchName).HasMaxLength(150).IsRequired();
        builder.Property(b => b.SkillLevel).HasMaxLength(100).IsRequired();
        builder.Property(b => b.GenderRestriction).HasMaxLength(50);
        builder.Property(b => b.PricePerPlayer).HasPrecision(10, 2);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(b => b.Version).HasDefaultValue(0);
        builder.HasOne(b => b.EventTimeSlot).WithMany(t => t.Batches).HasForeignKey(b => b.EventTimeSlotId);
    }
}
