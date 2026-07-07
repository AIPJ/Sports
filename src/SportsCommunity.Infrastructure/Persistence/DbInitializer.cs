using Microsoft.EntityFrameworkCore;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;
using SportsCommunity.Infrastructure.Identity;

namespace SportsCommunity.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await SeedUsersAsync(context);
        await SeedCommunityAdminCommunityAsync(context);
        await UpdateCommunityCoordinatesAsync(context);
    }

    private static async Task SeedUsersAsync(ApplicationDbContext context)
    {
        if (await context.UsersSet.AnyAsync())
            return;

        var hasher = new PasswordHasher();
        var superAdmin = new User
        {
            Email = "admin@sportscommunity.local",
            PasswordHash = hasher.Hash("Admin@12345"),
            FirstName = "Super",
            LastName = "Admin",
            Role = UserRole.SuperAdmin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var communityAdmin = new User
        {
            Email = "communityadmin@sportscommunity.local",
            PasswordHash = hasher.Hash("Admin@12345"),
            FirstName = "Rohan",
            LastName = "Sharma",
            Role = UserRole.CommunityAdmin,
            IsActive = true,
            PhoneNumber = "9876543210",
            CreatedAt = DateTime.UtcNow
        };

        context.UsersSet.AddRange(superAdmin, communityAdmin);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCommunityAdminCommunityAsync(ApplicationDbContext context)
    {
        var communityAdmin = await context.UsersSet
            .FirstOrDefaultAsync(u => u.Email == "communityadmin@sportscommunity.local");

        if (communityAdmin is null)
            return;

        if (await context.CommunitiesSet.AnyAsync(c => c.OwnerId == communityAdmin.Id))
            return;

        var community = new Community
        {
            Name = "Bandra Badminton Club",
            Description = "Evening badminton sessions for all skill levels in Bandra West.",
            SportType = SportType.Badminton,
            City = "Mumbai",
            Address = "Carter Road Sports Complex, Bandra West",
            Latitude = 19.0596,
            Longitude = 72.8295,
            Visibility = CommunityVisibility.Public,
            OwnerId = communityAdmin.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = communityAdmin.Id
        };

        context.CommunitiesSet.Add(community);
        await context.SaveChangesAsync();

        context.CommunityMembersSet.Add(new CommunityMember
        {
            CommunityId = community.Id,
            UserId = communityAdmin.Id,
            Role = CommunityRole.Admin,
            JoinedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = communityAdmin.Id
        });

        context.CommunityAdminProfilesSet.Add(new CommunityAdminProfile
        {
            UserId = communityAdmin.Id,
            CommunityId = community.Id,
            DisplayName = communityAdmin.FullName,
            Address = community.Address,
            ContactEmail = communityAdmin.Email,
            PhoneNumber = communityAdmin.PhoneNumber,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = communityAdmin.Id
        });

        await context.SaveChangesAsync();
    }

    private static async Task UpdateCommunityCoordinatesAsync(ApplicationDbContext context)
    {
        var community = await context.CommunitiesSet
            .FirstOrDefaultAsync(c => c.Name == "Bandra Badminton Club");

        if (community is not null && (!community.Latitude.HasValue || !community.Longitude.HasValue))
        {
            community.Latitude = 19.0596;
            community.Longitude = 72.8295;
            await context.SaveChangesAsync();
        }
    }
}
