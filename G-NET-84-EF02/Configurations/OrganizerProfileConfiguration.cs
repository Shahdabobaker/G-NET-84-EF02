using G_NET_84_EF02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF02.Configurations;

public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
{
    public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Biography).HasMaxLength(1000);
        builder.Property(p => p.WebsiteUrl).HasMaxLength(300);
        builder.Property(p => p.LogoUrl).HasMaxLength(500);

        // One-to-One: Organizer <-> OrganizerProfile
        builder.HasOne(p => p.Organizer)
               .WithOne(o => o.Profile)
               .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}