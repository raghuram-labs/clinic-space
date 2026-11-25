using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("sites");
        builder.HasKey(site => site.Id);

        builder.Property(site => site.Name).IsRequired();
        builder.Property(site => site.RegionId).IsRequired();
        builder.HasIndex(site => new { site.RegionId, site.Name }).IsUnique();

        builder.HasOne(site => site.Region)
            .WithMany(region => region.Sites)
            .HasForeignKey(site => site.RegionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
