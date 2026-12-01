using Mala3bi.Core.Entities;
using Mala3bi.Core.Models;
using Mala3bi.Core.Services;

namespace Mala3bi.Tests
{
    public class SlotCalculatorTests
    {
        private static readonly TimeZoneInfo Damascus =
            TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus");

        private static readonly DateOnly Day = new(2026, 12, 10);
        private static readonly DateTime LongBefore = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        private static Fields MakeField(int closeHour = 22, int closeMinute = 30, int SlotMinutes = 90) =>
            new()
            {
                OpeningTime = new TimeOnly(15, 0),
                ClosingTime = new TimeOnly(closeHour, closeMinute),
                SlotMinutes = SlotMinutes
            };

        private static DateTime Utc(int hour, int minute) =>
            new(2026, 12, 10, hour, minute, 0, DateTimeKind.Utc);

        [Fact]
        public void Damascus_is_UTC_plus_3_in_winter_and_Summer()
        {
            Assert.Equal(TimeSpan.FromHours(3), Damascus.GetUtcOffset(new DateTime(2026, 1, 15, 12, 0, 0)));
            Assert.Equal(TimeSpan.FromHours(3), Damascus.GetUtcOffset(new DateTime(2026, 7, 15, 12, 0, 0)));
        }
        [Fact]
        public void GetAllSlots_15_to_2230_gives_five_back_to_back_slots()
        {
            var slots = new SlotCalculator(Damascus).GetAllSlots(MakeField(), Day);

            Assert.Equal(5, slots.Count);
            Assert.Equal(new TimeOnly(15, 0), slots[0].StartLocal);
            Assert.Equal(new TimeOnly(22, 30), slots[^1].EndLocal);
            for (var i = 1; i < slots.Count; i++)
                Assert.Equal(slots[i - 1].EndUtc, slots[i].StartUtc);
        }

        [Fact]
        public void GetAllSlots_converts_Damascus_time_to_UTC()
        {
            var slots = new SlotCalculator(Damascus).GetAllSlots(MakeField(), Day);

            Assert.Equal(Utc(12, 0), slots[0].StartUtc);
            Assert.Equal(Utc(13, 30), slots[0].EndUtc);
        }

        [Fact]
        public void GetAllSlots_drops_a_partial_slot_at_closing()
        {
            var slots = new SlotCalculator(Damascus).GetAllSlots(MakeField(closeHour: 22, closeMinute: 0), Day);

            Assert.Equal(4, slots.Count);
            Assert.Equal(new TimeOnly(21, 0), slots[^1].EndLocal);
        }

        [Fact]
        public void GetAllSlots_throws_when_slot_length_is_zero()
        {
            var calculator = new SlotCalculator(Damascus);

            Assert.Throws<ArgumentException>(() => calculator.GetAllSlots(MakeField(SlotMinutes: 0), Day));
        }

        [Fact]
        public void GetFreeSlots_hides_a_booked_slot_but_not_the_next_one()
        {
            var booked = new[] { new TimeRange(Utc(12, 0), Utc(13, 30)) };

            var free = new SlotCalculator(Damascus).GetFreeSlots(MakeField(), Day, booked, LongBefore);

            Assert.Equal(4, free.Count);
            Assert.Equal(Utc(13, 30), free[0].StartUtc);
        }

        [Fact]
        public void GetFreeSlots_hides_two_slots_for_a_180_minute_booking()
        {
            var booked = new[] { new TimeRange(Utc(12, 0), Utc(15, 0)) };

            var free = new SlotCalculator(Damascus).GetFreeSlots(MakeField(), Day, booked, LongBefore);

            Assert.Equal(3, free.Count);
            Assert.Equal(Utc(15, 0), free[0].StartUtc);
        }

        [Fact]
        public void GetFreeSlots_hides_slots_that_already_started()
        {
            var now = Utc(13, 0);

            var free = new SlotCalculator(Damascus).GetFreeSlots(MakeField(), Day, Array.Empty<TimeRange>(), now);

            Assert.Equal(4, free.Count);
            Assert.Equal(Utc(13, 30), free[0].StartUtc);
        }
    }
}
