
namespace Mala3bi.Core.DTOs
{
    public record GoogleLoginRequest(string? IdToken);

    public record GoogleUserInfo(string Subject, string Email, string Name, string? PictureUrl);


    public record UserDto(Guid Id, string Name, string Email, string? PictureUrl, string Role);

    public record AuthResponseDto(string AccessToken, DateTime ExpiresAtUtc, UserDto User);

}
