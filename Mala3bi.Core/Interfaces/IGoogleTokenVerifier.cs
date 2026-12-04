using Mala3bi.Core.DTOs;

namespace Mala3bi.Core.Interfaces
{
    public interface IGoogleTokenVerifier
    {
        Task<GoogleUserInfo?> VerifyAsync(string idToken);

    }
}
