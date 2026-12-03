using System.Globalization;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Mala3bi.Core.Interfaces;
using Mala3bi.Core.Models;
using Mala3bi.Core.Rules;
using Mala3bi.Core.Services;
using Microsoft.EntityFrameworkCore;
using Mala3bi.Infrastructure.Data;


namespace Mala3bi.Infrastructure.Services
{
    public class FieldService : IFieldService
    {
        private readonly AppDbContext _Db;
        private readonly SlotCalculator _calculator;
        private readonly TimeProvider _clock;


        public FieldService(AppDbContext db, SlotCalculator calculator, TimeProvider clock)
        {
            _Db = db;
            _calculator = calculator;
            _clock = clock;
        }


        public async Task<List<FieldSummaryDto>> GetFieldsAsync(DateOnly date, CancellationToken ct)
        {
            var Fields = await _Db.Fields.AsNoTracking()
                .Include(f => f.Photos)
                .Where(f => f.IsActive)
                .OrderBy(f => f.Name)
                .ToListAsync(ct);

            var free = await GetFreeSlotsByFieldAsync(Fields, date, ct);


            return Fields.Select(f => new FieldSummaryDto(
                f.Id, f.Name, f.Area, f.Surface.ToString(), f.PlayersPerSide,
                f.PricePerSlot, f.Currency, f.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).FirstOrDefault(),
                free[f.Id].Take(3).Select(ToDto).ToList())).ToList();
        }


        public async Task<FieldDetailsDto?> GetFieldAsync(Guid Id, CancellationToken ct)
        {
            var f = await _Db.Fields.AsNoTracking()
                .Include(x => x.Photos)
                .FirstOrDefaultAsync(x => x.Id == Id && x.IsActive, ct);

            if (f is null)
                return null;


            return new FieldDetailsDto(
                f.Id, f.Name, f.Area, f.Address, f.Description,
                f.Surface.ToString(), f.PlayersPerSide, f.PricePerSlot, f.Currency,
                f.SlotMinutes, BookingRules.MaxSlotPerBooking, f.Facilities,
                f.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).ToList());
        }

        public async Task<FieldSlotsDto?>GetFreeSlotsAsync(Guid FieldId, DateOnly date, CancellationToken ct)
        {
            var f = await _Db.Fields.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == FieldId && x.IsActive, ct);

            if (f is null)
                return null;

            var free = await GetFreeSlotsByFieldAsync(new List<Fields> { f }, date, ct);
            return new FieldSlotsDto(date, free[f.Id].Select(ToDto).ToList());
        }

        private async Task<Dictionary<Guid, List<TimeSlot>>> GetFreeSlotsByFieldAsync(
            List<Fields> fields, DateOnly date, CancellationToken ct)
        {
            var all = fields.SelectMany(f => _calculator.GetAllSlots(f, date)).ToList();
            var ranges = new Dictionary<Guid, List<TimeRange>>();

            if (all.Count > 0)
            {
                var windowStart = all.Min(s => s.StartUtc);
                var windowEnd = all.Max(s => s.EndUtc);
                var FieldIds = fields.Select(f => f.Id).ToList();


                var rows = await _Db.Bookings.AsNoTracking()
                    .Where(b => FieldIds.Contains(b.FieldId)
                    && b.Status == BookingStatus.Confirmed
                    && b.StartUtc < windowEnd
                    && b.EndUtc < windowStart)
                    .Select(b => new { b.FieldId, b.StartUtc, b.EndUtc })
                    .ToListAsync(ct);

                ranges = rows.GroupBy(r => r.FieldId)
                    .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => new TimeRange(r.StartUtc, r.EndUtc)).ToList());
            }



            var now = _clock.GetUtcNow().UtcDateTime;


            return fields.ToDictionary(
                f => f.Id,
                f => _calculator
                .GetFreeSlots(
                f, date, ranges.GetValueOrDefault(f.Id) ?? new List<TimeRange>(), now));

        }


        private static SlotDto ToDto(TimeSlot s) => new(
            s.StartUtc,
            s.EndUtc,
            s.StartLocal.ToString("HH:mm", CultureInfo.InvariantCulture),
            s.EndLocal.ToString("HH:mm", CultureInfo.InvariantCulture));
            


    }
}
