using Mala3bi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Mala3bi.Infrastructure.Data.Configurations
{
    public class FieldConfiguration : IEntityTypeConfiguration<Fields>
    {
        public void Configure(EntityTypeBuilder<Fields> builder)
        {
            builder.ToTable("Fields");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.Name).IsRequired().HasMaxLength(200);
            builder.Property(f => f.Area).IsRequired().HasMaxLength(200);
            builder.Property(f => f.Address).HasMaxLength(500);
            builder.Property(f => f.Description).HasMaxLength(2000);

            builder.Property(f => f.Surface).HasConversion<string>().HasMaxLength(20);
            builder.Property(f => f.PricePerSlot).HasPrecision(12, 2);
            builder.Property(f => f.Currency).IsRequired().HasMaxLength(10);

            builder.HasOne(f => f.Owner)
                   .WithMany()
                   .HasForeignKey(f => f.OwnerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(f => f.Photos)
                   .WithOne(p => p.Field)
                   .HasForeignKey(p => p.FieldId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Bookings)
                   .WithOne(b => b.Fields)
                   .HasForeignKey(b => b.FieldId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
