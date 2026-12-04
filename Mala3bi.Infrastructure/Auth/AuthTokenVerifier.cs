using Microsoft.Extensions.Options;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Interfaces;
using Google.Apis.Auth;

namespace Mala3bi.Infrastructure.Auth
{
    public class GoogleTokenVerifier : IGoogleTokenVerifier
    {

        private readonly GoogleSettings _Settings;

        public GoogleTokenVerifier(IOptions<GoogleSettings> settings)
        {
            _Settings = settings.Value;
        }

        public async Task<GoogleUserInfo?> VerifyAsync(string idToken)
        {
            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(

                    idToken, new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = new[] { _Settings.ClientId }
                    });

                if (string.IsNullOrWhiteSpace(payload.Email))
                    return null;
                return new GoogleUserInfo
                    (
                    payload.Subject, payload.Email, payload.Name ?? payload.Email, payload.Picture
                    );

            }

            catch (InvalidJwtException)

            {
                return null;
            }

        }


    }
}
