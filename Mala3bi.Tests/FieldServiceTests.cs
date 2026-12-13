using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Mala3bi.Core.Services;
using Mala3bi.Infrastructure.Services;

namespace Mala3bi.Tests;

public class FieldServiceTests : IClassFixture<DbFixture>
{
    private static readonly TimeZoneInfo Damascus =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus");

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Day = new(2026, 12, 10);

    private readonly DbFixture _fixture;

    public FieldServiceTests(DbFixture fixture)
    {
        _fixture = fixture;
    }

    private static DateTime Utc(int hour, int minute) =>
        new(2026, 12, 10, hour, minute, 0, DateTimeKind.Utc);

    private FieldService CreateService(Mala3bi.Infrastructure.Data.AppDbContext db) =>
        new(db, new SlotCalculator(Damascus), new FixedClock(Now));

    private async Task<Guid> SeedFieldWithBookingAsync(BookingStatus status)
    {
        await using var db = _fixture.CreateContext();

        var owner = new User
        {
            GoogleSubject = "test-" + Guid.NewGuid(),
            Email = "owner@test.local",
            Name = "Owner",
            Role = UserRole.Owner
        };

        var player = new User
        {
            GoogleSubject = "test-" + Guid.NewGuid(),
            Email = "player@test.local",
            Name = "Player"
        };

        var field = new Fields
        {
            Owner = owner,
            Name = "Service Test Field",
            Area = "Test",
            Surface = FieldSurface.Artificial,
            PlayersPerSide = 7,
            PricePerSlot = 150,
            Currency = "SYP",
            OpeningTime = new TimeOnly(15, 0),
            ClosingTime = new TimeOnly(22, 30),
            SlotMinutes = 90
        };

        db.Fields.Add(field);
        db.Users.Add(player);
        await db.SaveChangesAsync();

        db.Bookings.Add(new Booking
        {
            FieldId = field.Id,
            UserId = player.Id,
            StartUtc = Utc(12, 0),
            EndUtc = Utc(13, 30),
            PriceAtBooking = 150,
            Currency = "SYP",
            Status = status,
            CreatedAtUtc = Now.UtcDateTime
        });
        await db.SaveChangesAsync();

        return field.Id;
    }

    [Fact]
    public async Task GetFreeSlots_hides_a_confirmed_booking()
    {
        var fieldId = await SeedFieldWithBookingAsync(BookingStatus.Confirmed);

        await using var db = _fixture.CreateContext();
        var result = await CreateService(db).GetFreeSlotsAsync(fieldId, Day, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(4, result.Slots.Count);
        Assert.DoesNotContain(result.Slots, s => s.StartUtc == Utc(12, 0));
        Assert.Equal(Utc(13, 30), result.Slots[0].StartUtc);
    }

    [Fact]
    public async Task GetFreeSlots_still_shows_a_slot_whose_booking_was_cancelled()
    {
        var fieldId = await SeedFieldWithBookingAsync(BookingStatus.Cancelled);

        await using var db = _fixture.CreateContext();
        var result = await CreateService(db).GetFreeSlotsAsync(fieldId, Day, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(5, result.Slots.Count);
        Assert.Contains(result.Slots, s => s.StartUtc == Utc(12, 0));
    }

    [Fact]
    public async Task GetFields_next_free_slots_skip_a_booked_slot()
    {
        var fieldId = await SeedFieldWithBookingAsync(BookingStatus.Confirmed);

        await using var db = _fixture.CreateContext();
        var fields = await CreateService(db).GetFieldsAsync(Day, CancellationToken.None);

        var field = Assert.Single(fields, f => f.Id == fieldId);
        Assert.Equal(3, field.NextFreeSlots.Count);
        Assert.Equal(Utc(13, 30), field.NextFreeSlots[0].StartUtc);
    }
}