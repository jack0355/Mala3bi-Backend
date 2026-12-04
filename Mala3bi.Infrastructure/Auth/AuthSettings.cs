

namespace Mala3bi.Infrastructure.Auth
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public int ExpiryDats { get; set; } = 7;
    }




    public class GoogleSettings
    {
        public string ClientId { get; set; } = string.Empty;
    }
}
