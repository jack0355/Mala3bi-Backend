using Mala3bi.Core.Common;
using Mala3bi.Core.DTOs;
using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Mala3bi.Core.Interfaces;
using Mala3bi.Core.Rules;
using Mala3bi.Core.Services;
using Mala3bi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Npgsql;
using System;
using System.Globalization;


namespace Mala3bi.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _Db;
        private readonly BookingPolicy _policy;
        private readonly TimeProvider _clock;
        private readonly TimeZoneInfo _timezone;

        public BookingService(AppDbContext db, BookingPolicy policy, TimeProvider clock, TimeZoneInfo timezone)
        {
            _Db = db;
            _policy = policy;
            _clock = clock;
            _timezone = timezone;
        }


        public async Task<Result<BookingDto>> CreateAsync(Guid UserId, CreateingBookingRequest request, CancellationToken ct)
        {
            var now = _clock.GetUtcNow().UtcDateTime;

            var field = await _Db.Fields.AsNoTracking()
                .Include(f => f.Photos)
                .FirstOrDefaultAsync(f => f.Id == request.FieldId && f.IsActive, ct);

            if (field is null)
                return Result<BookingDto>.Fail(ErrorCode.FieldNotFound);

            var plan = _policy.Plan(field, request.StartUtc.UtcDateTime, request.Slots, now);
            if (!plan.IsSuccess)
                return Result<BookingDto>.Fail(plan.Error!.Value);

            var active = await _Db.Bookings.CountAsync(
                b => b.UserId == UserId && b.Status == BookingStatus.Confirmed && b.EndUtc > now, ct);

            if (active >= BookingRules.MaxActiveBookings)
                return Result<BookingDto>.Fail(ErrorCode.TooManyActiveBookings);

            var booking = new Booking
            {
                FieldId = field.Id,
                UserId = UserId,
                StartUtc = plan.Value!.StartUtc,
                EndUtc = plan.Value.EndUtc,
                PriceAtBooking = plan.Value.TotalPrice,
                Currency = field.Currency,
                Status = BookingStatus.Confirmed,
                CreatedAtUtc = now
            };

            _Db.Bookings.Add(booking);

            try
            {
                await _Db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation })
            {
                return Result<BookingDto>.Fail(ErrorCode.SlotAlreadyBooked);
            }

            return Result<BookingDto>.Success(ToDto(booking, field, now));

        }

        public async Task<List<BookingDto>> GetMyBookingAsync(Guid userId, bool UpComing, CancellationToken ct)
        {
            var now = _clock.GetUtcNow().UtcDateTime;


            IQueryable<Booking> query = _Db.Bookings.AsNoTracking()
                .Include(b => b.Fields).ThenInclude(f => f.Photos)
                .Where(b => b.UserId == userId);

            query = UpComing
           ? query.Where(b => b.Status == BookingStatus.Confirmed && b.EndUtc > now)
                  .OrderBy(b => b.StartUtc)
           : query.Where(b => b.Status == BookingStatus.Cancelled || b.EndUtc <= now)
                  .OrderByDescending(b => b.StartUtc);

            var bookings = await query.ToListAsync(ct);
            return bookings.Select(b => ToDto(b, b.Fields, now)).ToList();

        }

        public async Task<Result<BookingDto>> CancelAsync(Guid userId, Guid BookingId, CancellationToken ct)
        {
            var now = _clock.GetUtcNow().UtcDateTime;

            var booking = await _Db.Bookings
                .Include(b => b.Fields).ThenInclude(f => f.Photos)
                .FirstOrDefaultAsync(b => b.Id == BookingId && b.UserId == userId, ct);

            if (booking is null)
                return Result<BookingDto>.Fail(ErrorCode.BookingNotFound);

            if (booking.Status == BookingStatus.Cancelled)
                return Result<BookingDto>.Fail(ErrorCode.AlreadyCancelled);

            if (!_policy.CanCancel(booking, now))
                return Result<BookingDto>.Fail(ErrorCode.CancellationTooLate);

            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAtUtc = now;
            await _Db.SaveChangesAsync(ct);

            return Result<BookingDto>.Success(ToDto(booking, booking.Fields, now));
        }

        private BookingDto ToDto(Booking b, Fields f, DateTime now)
        {
            var startLocal = TimeZoneInfo.ConvertTimeFromUtc(b.StartUtc, _timezone);
            var endLocal = TimeZoneInfo.ConvertTimeFromUtc(b.EndUtc, _timezone);
            var slots = (int)Math.Round((b.EndUtc - b.StartUtc).TotalMinutes / f.SlotMinutes);
            var photo = f.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).FirstOrDefault();

            return new BookingDto(
                b.Id, b.FieldId, f.Name, photo,
                b.StartUtc, b.EndUtc,
                startLocal.ToString("HH:mm", CultureInfo.InvariantCulture),
                endLocal.ToString("HH:mm", CultureInfo.InvariantCulture),
                slots, b.PriceAtBooking, b.Currency,
                b.Status.ToString(), _policy.CanCancel(b, now));
        }
    }
}
