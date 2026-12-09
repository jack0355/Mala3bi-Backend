using Mala3bi.Core.DTOs;
using Mala3bi.Core.Interfaces;

namespace Mala3bi.Api.Dev
{
    public class DevGoogleTokenVerifier : IGoogleTokenVerifier
    {
        private const string Prefix = "dev:";


        public Task<GoogleUserInfo?> VerifyAsync(string idToken)
        {
            if (!idToken.StartsWith(Prefix, StringComparison.Ordinal) || idToken.Length == Prefix.Length)
                return Task.FromResult<GoogleUserInfo?>(null);

            var email = idToken[Prefix.Length..].Trim().ToLowerInvariant();
            var name = email.Split('@')[0];


            return Task.FromResult<GoogleUserInfo?>(
                new GoogleUserInfo("dev-" + email, email, name, null));
        }
    }
}
