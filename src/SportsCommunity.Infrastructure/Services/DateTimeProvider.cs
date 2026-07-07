using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
