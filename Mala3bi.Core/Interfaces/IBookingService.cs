using Mala3bi.Core.Common;
using Mala3bi.Core.DTOs;
namespace Mala3bi.Core.Interfaces;

public interface IBookingService
{
    Task<Result<BookingDto>> CreateAsync(Guid userId, CreateingBookingRequest request, CancellationToken ct);
    Task<List<BookingDto>> GetMyBookingAsync(Guid userId, bool UpComing, CancellationToken ct);

    Task<Result<BookingDto>> CancelAsync(Guid userId, Guid BookingId, CancellationToken ct);


}

