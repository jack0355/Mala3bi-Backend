using Mala3bi.Core.Common;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Mala3bi.Core.Services;
using Mala3bi.Infrastructure.Data;
using Mala3bi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Mala3bi.Tests
{
    public class BookingConcurrencyTests : IClassFixture<DbFixture>
    {
        private static readonly TimeZoneInfo Damascus =
            TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus");

        private static readonly DateTimeOffset Now = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        private readonly DbFixture _fixture;

        public BookingConcurrencyTests(DbFixture fixture)
        {
            _fixture = fixture;
        }

        private sealed class FixedClock : TimeProvider
        {
            private readonly DateTimeOffset _now;
            public FixedClock(DateTimeOffset now) => _now = now;
            public override DateTimeOffset GetUtcNow() => _now;
        }

        private static DateTimeOffset Slot(int hour, int minute) =>
            new(new DateTime(2026, 12, 10, hour, minute, 0, DateTimeKind.Utc));


        private static BookingService CreateService(AppDbContext db)
        {
            var policy = new BookingPolicy(new SlotCalculator(Damascus), Damascus);
            return new BookingService(db, policy, new FixedClock(Now), Damascus);
        }

        private async Task<(Guid FieldId, List<Guid> UserIds)> SeedAsync(int userCount)
        {
            await using var db = _fixture.CreateContext();

            var owner = new User
            {
                GoogleSubject = "test-" + Guid.NewGuid(),
                Email = "owner@test.local",
                Name = "Owner",
                Role = UserRole.Owner
            };

            var users = Enumerable.Range(0, userCount)
            .Select(i => new User
            {
                GoogleSubject = "test-" + Guid.NewGuid(),
                Email = $"user{i}@test.local",
                Name = $"User {i}"
            })
            .ToList();

            var field = new Fields
            {
                Owner = owner,
                Name = "Test Field",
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
            db.Users.AddRange(users);
            await db.SaveChangesAsync();


            return (field.Id, users.Select(u => u.Id).ToList());
        }
        private async Task<Result<BookingDto>[]> RunTogetherAsync(
        params (Guid UserId, CreateingBookingRequest Request)[] calls)
        {
            var go = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var tasks = calls.Select(async call =>
            {
                await using var db = _fixture.CreateContext();
                var service = CreateService(db);

                await go.Task;
                return await service.CreateAsync(call.UserId, call.Request, CancellationToken.None);
            }).ToList();

            go.SetResult();
            return await Task.WhenAll(tasks);
        }

        [Fact]
        public async Task Eight_people_booking_the_same_slot_at_once_only_one_wins()
        {
            var (fieldId, userIds) = await SeedAsync(8);
            var request = new CreateingBookingRequest(fieldId, Slot(12, 0), 1);

            var results = await RunTogetherAsync(userIds.Select(id => (id, request)).ToArray());

            Assert.Single(results, r => r.IsSuccess);
            Assert.All(results.Where(r => !r.IsSuccess),
                r => Assert.Equal(ErrorCode.SlotAlreadyBooked, r.Error));

            await using var db = _fixture.CreateContext();
            var saved = await db.Bookings.CountAsync(
                b => b.FieldId == fieldId && b.Status == BookingStatus.Confirmed);
            Assert.Equal(1, saved);
        }

        [Fact]
        public async Task A_180_minute_booking_and_an_overlapping_90_minute_booking_cannot_both_succeed()
        {
            var (fieldId, userIds) = await SeedAsync(2);
            var twoSlots = new CreateingBookingRequest(fieldId, Slot(12, 0), 2);
            var oneSlot = new CreateingBookingRequest(fieldId, Slot(13, 30), 1);

            var results = await RunTogetherAsync(
                (userIds[0], twoSlots),
                (userIds[1], oneSlot));

            Assert.Single(results, r => r.IsSuccess);
            Assert.Single(results, r => r.Error == ErrorCode.SlotAlreadyBooked);
        }

        [Fact]
        public async Task A_cancelled_booking_frees_the_slot_for_someone_else()
        {
            var (fieldId, userIds) = await SeedAsync(2);
            var request = new CreateingBookingRequest(fieldId, Slot(12, 0), 1);

            await using var db1 = _fixture.CreateContext();
            var first = await CreateService(db1).CreateAsync(userIds[0], request, CancellationToken.None);
            Assert.True(first.IsSuccess);

            await using var db2 = _fixture.CreateContext();
            var cancelled = await CreateService(db2).CancelAsync(userIds[0], first.Value!.Id, CancellationToken.None);
            Assert.True(cancelled.IsSuccess);

            await using var db3 = _fixture.CreateContext();
            var second = await CreateService(db3).CreateAsync(userIds[1], request, CancellationToken.None);
            Assert.True(second.IsSuccess);
        }
    }
}

