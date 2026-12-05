using System.Security.Claims;
using Mala3bi.Api.Models;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Interfaces;
using Mala3bi.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mala3bi.Api.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("auth/Google")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest? Request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(Request?.IdToken))
                return BadRequest(ApiError.MissingToken());

            var result = await _auth.LoginWithGoogleAsync(Request.IdToken, ct);

            return result is null ? Unauthorized(ApiError.InvalidGoogleToken()) : Ok(result);

        }


        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
                return Unauthorized(ApiError.InvalidToken());

            var user = await _auth.GetUserAsync(userId, ct);
            return user is null? Unauthorized(ApiError.InvalidToken()) : Ok(user); 

        }


    }
}
