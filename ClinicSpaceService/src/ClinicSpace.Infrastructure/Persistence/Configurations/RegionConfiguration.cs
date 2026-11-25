using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");
        builder.HasKey(region => region.Id);

        builder.Property(region => region.Name).IsRequired();
        builder.HasIndex(region => region.Name).IsUnique();

        builder.HasMany(region => region.Sites)
            .WithOne(site => site.Region)
            .HasForeignKey(site => site.RegionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
