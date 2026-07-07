using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SportsCommunity.Application;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Infrastructure.Identity;
using SportsCommunity.Infrastructure.Payments;
using SportsCommunity.Infrastructure.Persistence;
using SportsCommunity.Infrastructure.Services;
using System.Text;

namespace SportsCommunity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRazorpayService, RazorpayService>();
        services.AddScoped<ICashfreeService, CashfreeService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IPincodeGeocodingService, PincodeGeocodingService>();
        services.AddScoped<IMemberLocationService, MemberLocationService>();

        services.AddHostedService<PendingBookingCleanupService>();

        services.AddHttpClient("PincodeGeocoder", client =>
        {
            client.BaseAddress = new Uri("https://api.zippopotam.us/");
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        var useSqlite = configuration.GetValue<bool>("UseSqlite");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (useSqlite)
            {
                options.UseSqlite(
                    configuration.GetConnectionString("SqliteConnection") ?? "Data Source=sportscommunity.db");
            }
            else
            {
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npgsql => npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            }
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddHttpClient("Razorpay", client =>
        {
            client.BaseAddress = new Uri("https://api.razorpay.com/v1/");
        });

        services.AddHttpClient("Cashfree", (sp, client) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var env = config["Cashfree:Environment"] ?? "sandbox";
            var baseUrl = string.Equals(env, "production", StringComparison.OrdinalIgnoreCase)
                ? "https://api.cashfree.com/pg/"
                : "https://sandbox.cashfree.com/pg/";
            client.BaseAddress = new Uri(baseUrl);
        });

        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret is not configured.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("SuperAdmin", p => p.RequireRole("SuperAdmin"));
            options.AddPolicy("CommunityAdmin", p => p.RequireRole("SuperAdmin", "CommunityAdmin"));
            options.AddPolicy("Member", p => p.RequireRole("SuperAdmin", "CommunityAdmin", "Member"));
        });

        services.AddApplication();

        return services;
    }
}
