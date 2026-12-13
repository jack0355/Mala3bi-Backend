using System.Text.Json;
using Mala3bi.Core.DTOs;

namespace Mala3bi.Tests;

public class DtoJsonTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private static string[] Names(object dto) =>
        JsonDocument.Parse(JsonSerializer.Serialize(dto, dto.GetType(), Web))
            .RootElement.EnumerateObject()
            .Select(p => p.Name)
            .OrderBy(n => n)
            .ToArray();

    private static string[] Sorted(params string[] names) => names.OrderBy(n => n).ToArray();

    [Fact]
    public void FieldSummaryDto_uses_the_contract_names()
    {
        var dto = new FieldSummaryDto(Guid.NewGuid(), "n", "a", "Artificial", 7, 150m, "SYP", null, new());

        Assert.Equal(
            Sorted("id", "name", "area", "surface", "playersPerSide", "pricePerSlot",
                   "currency", "mainPhotoUrl", "nextFreeSlots"),
            Names(dto));
    }

    [Fact]
    public void FieldDetailsDto_uses_the_contract_names()
    {
        var dto = new FieldDetailsDto(Guid.NewGuid(), "n", "a", null, null, "Natural", 6, 100m, "SYP",
                                      90, 2, new(), new());

        Assert.Equal(
            Sorted("id", "name", "area", "address", "description", "surface", "playersPerSide",
                   "pricePerSlot", "currency", "slotMinutes", "maxSlotsPerBooking",
                   "facilities", "photos"),
            Names(dto));
    }

    [Fact]
    public void BookingDto_uses_the_contract_names()
    {
        var now = DateTime.UtcNow;
        var dto = new BookingDto(Guid.NewGuid(), Guid.NewGuid(), "f", null, now, now, "17:00", "18:30",
                                 1, 150m, "SYP", "Confirmed", true);

        Assert.Equal(
            Sorted("id", "fieldId", "fieldName", "fieldPhotoUrl", "startUtc", "endUtc",
                   "startLocal", "endLocal", "slots", "price", "currency", "status", "canCancel"),
            Names(dto));
    }
}