using Mala3bi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;



namespace Mala3bi.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);


            builder.Property(u => u.GoogleSubject).IsRequired().HasMaxLength(100);
            builder.HasIndex(u => u.GoogleSubject).IsUnique();


            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
            builder.Property(u => u.Name).IsRequired().HasMaxLength(200);
            builder.Property(u => u.PictureURL).HasMaxLength(1000);

            builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        }
    }
}
