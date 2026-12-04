using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Entities;
using Mala3bi.Core.Interfaces;
using Mala3bi.Infrastructure.Auth;
using Mala3bi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Npgsql;


namespace Mala3bi.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IGoogleTokenVerifier _google;
        private readonly JwtSettings _jwt;
        private readonly TimeProvider _clock;

        public AuthService(AppDbContext db, IGoogleTokenVerifier google, JwtSettings jwt, TimeProvider clock)
        {
            _db = db;
            _google = google;
            _jwt = jwt;
            _clock = clock;
        }


        public async Task<AuthResponseDto?> LoginWithGoogleAsync(string idToken, CancellationToken ct)
        {
            var info = await _google.VerifyAsync(idToken);
            if (info is null)
                return null;

            var user = await FindOrCreateUserAsync(info, ct);
            var (token, ExpiresAtUtc) = CreateToken(user);

            return new AuthResponseDto(token, ExpiresAtUtc, ToDto(user));
        }
        public async Task<UserDto?>GetUserAsync(Guid userId ,CancellationToken ct)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
            return user is null ? null : ToDto(user);
        }


        //------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------
        private async Task<User> FindOrCreateUserAsync(GoogleUserInfo info, CancellationToken ct)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.GoogleSubject == info.Subject, ct);


            if (user is null)
            {
                user = new User
                {
                    GoogleSubject = info.Subject,
                    Email = info.Email,
                    Name = info.Name,
                    PictureURL = info.PictureUrl
                };
                _db.Users.Add(user);


                try
                {
                    await _db.SaveChangesAsync(ct);
                    return user;
                }

                catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
                {
                    _db.Entry(user).State = EntityState.Detached;
                    return await _db.Users.FirstAsync(u => u.GoogleSubject == info.Subject, ct);

                }

            }



            if (user.Name != info.Name || user.Email != info.Email || user.PictureURL != info.PictureUrl)
            {
                user.Name = info.Name;
                user.Email = info.Email;
                user.PictureURL = info.PictureUrl;
                await _db.SaveChangesAsync(ct);
            }

            return user;

        }

        private (string Token, DateTime ExpiresAtUtc) CreateToken(User user)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var expires = now.AddDays(_jwt.ExpiryDats);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub , user.Id.ToString()) ,
                new Claim("role" ,user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var jwt = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, now, expires, credentials);

            return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);

        }

        private static UserDto ToDto(User u) =>
       new(u.Id, u.Name, u.Email, u.PictureURL, u.Role.ToString());
    }
}
