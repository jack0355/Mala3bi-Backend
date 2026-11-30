
namespace Mala3bi.Core.Models
{
    public record TimeSlot(DateTime StartUtc, DateTime EndUtc, TimeOnly StartLocal, TimeOnly EndLocal);

    public record TimeRange(DateTime StartUtc, DateTime EndUtc);
}
