using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace SportsCommunity.Application.Features.Communities.Common;

internal static class CommunityAdminUserFactory
{
    public static async Task<User> CreateCommunityAdminUserAsync(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTime,
        string email,
        string password,
        string firstName,
        string? lastName,
        string? phoneNumber,
        Guid createdBy,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (await context.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
            throw new ConflictException("This admin email is already registered. Use a different email.");

        if (!string.IsNullOrWhiteSpace(phoneNumber) &&
            await context.Users.AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken))
            throw new ConflictException("This phone number is already registered.");

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(password),
            FirstName = firstName.Trim(),
            LastName = lastName?.Trim() ?? string.Empty,
            PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim(),
            Role = UserRole.CommunityAdmin,
            IsActive = true,
            CreatedAt = dateTime.UtcNow,
            CreatedBy = createdBy
        };

        context.Add(user);
        return user;
    }

    public static async Task AttachAdminToCommunityAsync(
        IApplicationDbContext context,
        IDateTimeProvider dateTime,
        Community community,
        User adminUser,
        Guid actorId,
        CancellationToken cancellationToken)
    {
        community.OwnerId = adminUser.Id;
        community.UpdatedAt = dateTime.UtcNow;
        community.UpdatedBy = actorId;

        var existingMembership = await context.CommunityMembers
            .FirstOrDefaultAsync(m => m.CommunityId == community.Id && m.UserId == adminUser.Id, cancellationToken);

        if (existingMembership is null)
        {
            context.Add(new CommunityMember
            {
                CommunityId = community.Id,
                UserId = adminUser.Id,
                Role = CommunityRole.Admin,
                JoinedAt = dateTime.UtcNow,
                CreatedAt = dateTime.UtcNow,
                CreatedBy = actorId
            });
        }
        else
        {
            existingMembership.Role = CommunityRole.Admin;
        }

        var hasProfile = await context.CommunityAdminProfiles
            .AnyAsync(p => p.UserId == adminUser.Id && p.CommunityId == community.Id, cancellationToken);

        if (!hasProfile)
        {
            context.Add(new CommunityAdminProfile
            {
                UserId = adminUser.Id,
                CommunityId = community.Id,
                DisplayName = adminUser.FullName,
                ContactEmail = adminUser.Email,
                PhoneNumber = adminUser.PhoneNumber,
                Address = community.Address,
                CreatedAt = dateTime.UtcNow,
                CreatedBy = actorId
            });
        }
    }
}
