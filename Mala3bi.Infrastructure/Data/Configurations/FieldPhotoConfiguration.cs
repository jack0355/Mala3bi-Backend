using Mala3bi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mala3bi.Infrastructure.Data.Configurations
{
    public class FieldPhotoConfiguration : IEntityTypeConfiguration<FieldPhoto>
    {
        public void Configure(EntityTypeBuilder<FieldPhoto> builder)
        {
            builder.ToTable("FieldPhotos");
            builder.HasKey(p => p.Id);


            builder.Property(p => p.Url).IsRequired().HasMaxLength(1000);
        }
    }
}
