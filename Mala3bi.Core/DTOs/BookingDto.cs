using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mala3bi.Core.DTOs
{
    public record CreateingBookingRequest(Guid FieldId, DateTimeOffset StartUtc, int Slots);


    public record BookingDto(
        Guid Id, Guid FieldId, string FieldName, string? FieldPhotoUrl,
        DateTime StartUtc, DateTime EndUtc, string StartLocal, string EndLocal, 
        int Slots, decimal Price, string Currency, string Status, bool CanCancel);


}
