using Mala3bi.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mala3bi.Core.Entities
{
    public class Booking
    {
        public Guid Id { get; set; } = Guid.NewGuid();



        public Guid FieldId { get; set; }
        public Fields Fields { get; set; } = null!;


        public Guid UserId { get; set; }
        public User User { get; set; } = null!;


        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }


        public decimal PriceAtBooking { get; set; }
        public string Currency { get; set; } = string.Empty;



        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;


        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? CancelledAtUtc { get; set; }


    }

}
