namespace Mala3bi.Core.DTOs
{


    public record SlotDto(DateTime StartUtc, DateTime EndUtc, string StartLocal, string EndLocal);

    public record FieldSummaryDto(
        Guid Id, string name, string Area, string Surface, int PlayerPerSide, decimal PricePerSlot,
        string Currency, string? MainPhotoUrl, List<SlotDto> NextFreeSlots);

    public record FieldDetailsDto(
        Guid Id, string Namee, string Area, string? Address, string? Description,
        string Surface, int PlayersPerSide, decimal PricePerSlot, string Currency,
        int SlotMinutes, int MaxSlotsPerBooking, List<string> Facilities, List<string> Photos);

    public record FieldSlotsDto(DateOnly Date, List<SlotDto> Slots);

    

}
