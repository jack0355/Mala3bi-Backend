using Mala3bi.Api.Models;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Interfaces;
using Mala3bi.Core.Rules;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Mala3bi.Api.Controllers;

[ApiController]
[Route("api/v1/fields")]
public class FieldsController : ControllerBase
{
    private readonly IFieldService _fields;
    private readonly TimeProvider _clock;
    private readonly TimeZoneInfo _timeZone;

    public FieldsController(IFieldService fields, TimeProvider clock, TimeZoneInfo timeZone)
    {
        _fields = fields;
        _clock = clock;
        _timeZone = timeZone;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<FieldSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFields([FromQuery] string? date, CancellationToken ct)
    {
        if (!TryGetDate(date, out var day))
            return BadRequest(ApiError.InvalidDate());

        return Ok(await _fields.GetFieldsAsync(day, ct));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FieldDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetField(Guid id, CancellationToken ct)
    {
        var field = await _fields.GetFieldAsync(id, ct);
        return field is null ? NotFound(ApiError.FieldNotFound()) : Ok(field);
    }

    [HttpGet("{id:guid}/slots")]
    [ProducesResponseType(typeof(FieldSlotsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSlots(Guid id, [FromQuery] string? date, CancellationToken ct)
    {
        if (!TryGetDate(date, out var day))
            return BadRequest(ApiError.InvalidDate());

        var slots = await _fields.GetFreeSlotsAsync(id, day, ct);
        return slots is null ? NotFound(ApiError.FieldNotFound()) : Ok(slots);
    }

    private bool TryGetDate(string? text, out DateOnly day)
    {
        var localNow = TimeZoneInfo.ConvertTime(_clock.GetUtcNow(), _timeZone);
        var today = DateOnly.FromDateTime(localNow.DateTime);

        if (string.IsNullOrWhiteSpace(text))
        {
            day = today;
            return true;
        }

        if (!DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out day))
            return false;

        return day >= today && day <= today.AddDays(BookingRules.MaxDayAhead);
    }
}