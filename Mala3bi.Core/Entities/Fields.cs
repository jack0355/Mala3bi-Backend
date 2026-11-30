using Mala3bi.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mala3bi.Core.Entities
{
    public class Fields
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = null!;


        public string Name { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Description { get; set; }



        public FieldSurface Surface { get; set; }
        public int PlayersPerSide { get; set; }
        public List<string> Facilities { get; set; } = new();



        public decimal PricePerSlot { get; set; }
        public string Currency { get; set; } = "SYP";



        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public int SlotMinutes { get; set; } = 90;


        public bool IsActive { get; set; } = true;


        public List<FieldPhoto> Photos { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}
