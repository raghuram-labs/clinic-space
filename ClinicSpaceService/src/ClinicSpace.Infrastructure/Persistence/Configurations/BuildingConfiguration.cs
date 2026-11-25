using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("buildings");
        builder.HasKey(building => building.Id);

        builder.Property(building => building.Name).IsRequired();
        builder.Property(building => building.SiteId).IsRequired();

        builder.HasIndex(building => new { building.SiteId, building.Name }).IsUnique();

        builder.HasOne(building => building.Site)
            .WithMany(site => site.Buildings)
            .HasForeignKey(building => building.SiteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
