using SportsCommunity.Application.Common.Models;

namespace SportsCommunity.Application.Common.Interfaces;

public interface IMemberLocationService
{
    Task<MemberLocation?> GetCurrentMemberLocationAsync(CancellationToken cancellationToken = default);
}
