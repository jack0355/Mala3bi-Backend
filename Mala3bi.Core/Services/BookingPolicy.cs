using Mala3bi.Core.Common;
using Mala3bi.Core.Entities;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Rules;
using Mala3bi.Core.Enums;

namespace Mala3bi.Core.Services;

public record PlannedBooking(DateTime StartUtc, DateTime EndUtc, decimal TotalPrice);

public class BookingPolicy
{
    private readonly SlotCalculator _slotCalculator;
    private readonly TimeZoneInfo _timeZone;


    public BookingPolicy(SlotCalculator calculator, TimeZoneInfo timeZone)
    {
        _slotCalculator = calculator;
        _timeZone = timeZone;
    }


    public Result<PlannedBooking> Plan(Fields Field, DateTime StartUtc, int slots, DateTime nowUtc)
    {
        if (slots < 1 || slots > BookingRules.MaxSlotPerBooking)
            return Result<PlannedBooking>.Fail(ErrorCode.TooManySlots);

        if (StartUtc <= nowUtc)
            return Result<PlannedBooking>.Fail(ErrorCode.InvalidSlot);

        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(StartUtc, _timeZone));
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(nowUtc, _timeZone));


        if (date > today.AddDays(BookingRules.MaxDayAhead))
            return Result<PlannedBooking>.Fail(ErrorCode.InvalidSlot);

        var all = _slotCalculator.GetAllSlots(Field, date);
        var index = all.FindIndex(s => s.StartUtc == StartUtc);


        if (index < 0 || index + slots > all.Count)
            return Result<PlannedBooking>.Fail(ErrorCode.InvalidSlot);

        var end = all[index + slots - 1].EndUtc;

        return Result<PlannedBooking>.Success(
            new PlannedBooking(StartUtc, end, Field.PricePerSlot * slots));
    }

    public bool CanCancel(Booking booking , DateTime nowUtc)=>
        booking.Status == BookingStatus.Confirmed && booking.StartUtc - nowUtc >= TimeSpan.FromHours(BookingRules.CancelBeforeHours);



}

