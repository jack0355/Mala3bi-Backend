using Mala3bi.Core.DTOs;


namespace Mala3bi.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginWithGoogleAsync(string idToken, CancellationToken ct);
        Task<UserDto?> GetUserAsync(Guid Id, CancellationToken ct);
    }
}
