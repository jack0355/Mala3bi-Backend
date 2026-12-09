using Mala3bi.Core.Common;
using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Mala3bi.Core.Services;

namespace Mala3bi.Tests;

public class BookingPolicyTests
{
    private static readonly TimeZoneInfo Damascus =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus");

    private static readonly DateTime Now = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static BookingPolicy MakePolicy() => new(new SlotCalculator(Damascus), Damascus);

    private static Fields MakeField() => new()
    {
        OpeningTime = new TimeOnly(15, 0),
        ClosingTime = new TimeOnly(22, 30),
        SlotMinutes = 90,
        PricePerSlot = 150
    };

    private static DateTime Utc(int hour, int minute) =>
        new(2026, 12, 10, hour, minute, 0, DateTimeKind.Utc);

    private static Booking MakeBooking(DateTime start, BookingStatus status = BookingStatus.Confirmed) => new()
    {
        StartUtc = start,
        EndUtc = start.AddMinutes(90),
        Status = status
    };

    [Fact]
    public void Plan_one_slot_returns_the_slot_end_and_the_price()
    {
        var result = MakePolicy().Plan(MakeField(), Utc(13, 30), 1, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(Utc(13, 30), result.Value!.StartUtc);
        Assert.Equal(Utc(15, 0), result.Value.EndUtc);
        Assert.Equal(150m, result.Value.TotalPrice);
    }

    [Fact]
    public void Plan_two_slots_ends_at_the_second_slot_and_doubles_the_price()
    {
        var result = MakePolicy().Plan(MakeField(), Utc(12, 0), 2, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(Utc(15, 0), result.Value!.EndUtc);
        Assert.Equal(300m, result.Value.TotalPrice);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(-1)]
    public void Plan_rejects_a_slot_count_outside_the_allowed_range(int slots)
    {
        var result = MakePolicy().Plan(MakeField(), Utc(12, 0), slots, Now);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorCode.TooManySlots, result.Error);
    }

    [Fact]
    public void Plan_rejects_a_start_that_is_not_on_the_slot_grid()
    {
        var result = MakePolicy().Plan(MakeField(), Utc(12, 15), 1, Now);

        Assert.Equal(ErrorCode.InvalidSlot, result.Error);
    }

    [Fact]
    public void Plan_rejects_a_start_that_has_already_passed()
    {
        var result = MakePolicy().Plan(MakeField(), Utc(12, 0), 1, Utc(13, 0));

        Assert.Equal(ErrorCode.InvalidSlot, result.Error);
    }

    [Fact]
    public void Plan_rejects_two_slots_that_would_run_past_closing_time()
    {
        var result = MakePolicy().Plan(MakeField(), Utc(18, 0), 2, Now);

        Assert.Equal(ErrorCode.InvalidSlot, result.Error);
    }

    [Fact]
    public void Plan_accepts_a_date_exactly_14_days_ahead()
    {
        var now = new DateTime(2026, 11, 26, 0, 0, 0, DateTimeKind.Utc);

        var result = MakePolicy().Plan(MakeField(), Utc(12, 0), 1, now);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Plan_rejects_a_date_more_than_14_days_ahead()
    {
        var now = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc);

        var result = MakePolicy().Plan(MakeField(), Utc(12, 0), 1, now);

        Assert.Equal(ErrorCode.InvalidSlot, result.Error);
    }

    [Fact]
    public void CanCancel_is_true_when_the_start_is_3_hours_away()
    {
        Assert.True(MakePolicy().CanCancel(MakeBooking(Utc(12, 0)), Utc(9, 0)));
    }

    [Fact]
    public void CanCancel_is_true_exactly_2_hours_before_the_start()
    {
        Assert.True(MakePolicy().CanCancel(MakeBooking(Utc(12, 0)), Utc(10, 0)));
    }

    [Fact]
    public void CanCancel_is_false_when_the_start_is_1_hour_away()
    {
        Assert.False(MakePolicy().CanCancel(MakeBooking(Utc(12, 0)), Utc(11, 0)));
    }

    [Fact]
    public void CanCancel_is_false_for_an_already_cancelled_booking()
    {
        var booking = MakeBooking(Utc(12, 0), BookingStatus.Cancelled);

        Assert.False(MakePolicy().CanCancel(booking, Utc(0, 0)));
    }
}