using Mala3bi.Core.Entities;
using Mala3bi.Core.Models;

namespace Mala3bi.Core.Services
{
    public class SlotCalculator
    {
        private readonly TimeZoneInfo _timeZone;

        public SlotCalculator(TimeZoneInfo timeZone)
        {
            _timeZone = timeZone;
        }

        public List<TimeSlot> GetAllSlots(Fields Field, DateOnly Date)
        {
            if (Field.SlotMinutes <= 0)
                throw new ArgumentException("SlotMinutes must be greater than zero . ", nameof(Field));

            var slots = new List<TimeSlot>();
            var length = TimeSpan.FromMinutes(Field.SlotMinutes);
            var start = Date.ToDateTime(Field.OpeningTime);
            var close = Date.ToDateTime(Field.ClosingTime);


            while (start + length <= close)
            {
                var end = start + length;

                slots.Add(new TimeSlot(
               TimeZoneInfo.ConvertTimeToUtc(start, _timeZone),
               TimeZoneInfo.ConvertTimeToUtc(end, _timeZone),
               TimeOnly.FromDateTime(start),
               TimeOnly.FromDateTime(end)));

                start = end;
            }
            return slots;
        }


        public List<TimeSlot> GetFreeSlots(
            Fields field, DateOnly date, IEnumerable<TimeRange> booked, DateTime nowUtc)
        {
            var bookedList = booked.ToList();

            return GetAllSlots(field, date)
                .Where(s => s.StartUtc > nowUtc)
                .Where(s => !bookedList.Any(b => s.StartUtc < b.EndUtc && b.StartUtc < s.EndUtc))
                .ToList();
        }
    }
}
