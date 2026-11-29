using Mala3bi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mala3bi.Infrastructure.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("Bookings");
            builder.HasKey(b => b.Id);


            builder.Property(b => b.PriceAtBooking).HasPrecision(12, 2);
            builder.Property(b => b.Currency).IsRequired().HasMaxLength(10);
            builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(b => new { b.UserId, b.StartUtc });


        }
    }
}
