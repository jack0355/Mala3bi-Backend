using System.Security.Claims;
using Mala3bi.Api.Models;
using Mala3bi.Core.Common;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mala3bi.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookings;

        public BookingController(IBookingService bookingService)
        {
            _bookings = bookingService;
        }

        private bool TryGetUserId(out Guid UserId) =>
     Guid.TryParse(User.FindFirstValue("sub"), out UserId);

        [HttpPost("bookings")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateingBookingRequest? request, CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(ApiError.InvalidToken());

            if (request is null)
                return Fail(ErrorCode.InvalidSlot);

            var result = await _bookings.CreateAsync(userId, request, ct);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : Fail(result.Error!.Value);

        }


        [HttpGet("me/bookings")]
        [ProducesResponseType(typeof(List<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MyBookings([FromQuery] string? scope, CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(ApiError.InvalidToken());

            var upcoming = string.IsNullOrWhiteSpace(scope) || scope.Equals("upcoming", StringComparison.OrdinalIgnoreCase);
            var past = !string.IsNullOrWhiteSpace(scope) && scope.Equals("past", StringComparison.OrdinalIgnoreCase);

            if (!upcoming && !past)
                return BadRequest(ApiError.InvalidScope());

            return Ok(await _bookings.GetMyBookingAsync(userId, upcoming, ct));
        }


        [HttpPost("bookings/{id:guid}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> Cancel(Guid Id, CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(ApiError.InvalidToken());

            var result = await _bookings.CancelAsync(userId, Id, ct);
            return result.IsSuccess ? Ok(result.Value) : Fail(result.Error!.Value);
        }



        private IActionResult Fail(ErrorCode code)
        {
            var error = code switch
            {
                ErrorCode.FieldNotFound => ApiError.FieldNotFound(),
                ErrorCode.InvalidSlot => ApiError.InvalidSlot(),
                ErrorCode.TooManySlots => ApiError.TooManySlots(),
                ErrorCode.TooManyActiveBookings => ApiError.TooManyActiveBookings(),
                ErrorCode.SlotAlreadyBooked => ApiError.SlotAlreadyBooked(),
                ErrorCode.BookingNotFound => ApiError.BookingNotFound(),
                ErrorCode.CancellationTooLate => ApiError.CancellationTooLate(),
                ErrorCode.AlreadyCancelled => ApiError.AlreadyCancelled(),
                _ => throw new ArgumentOutOfRangeException(nameof(code), code, null)
            };
            return StatusCode(error.Status, error);
        }
    }
}
