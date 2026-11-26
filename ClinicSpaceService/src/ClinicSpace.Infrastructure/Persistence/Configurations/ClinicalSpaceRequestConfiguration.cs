using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class ClinicalSpaceRequestConfiguration : IEntityTypeConfiguration<ClinicalSpaceRequest>
{
    public void Configure(EntityTypeBuilder<ClinicalSpaceRequest> builder)
    {
        builder.ToTable("clinical_space_requests");
        builder.HasKey(request => request.Id);

        builder.Property(request => request.Id)
            .HasMaxLength(36)
            .HasDefaultValueSql("('CSR' || nextval('\"ClinicalSpaceRequestIdSequence\"')::text)")
            .ValueGeneratedOnAdd();
        builder.Property(request => request.BuildingId).IsRequired();
        builder.Property(request => request.RequestedBy).IsRequired();
        builder.Property(request => request.BudgetId).IsRequired();
        builder.Property(request => request.RequestedStartDate).IsRequired();
        builder.Property(request => request.RequestedEndDate).IsRequired();
        builder.Property(request => request.IsSinkRequired).IsRequired();
        builder.Property(request => request.IsClinicalCouchRequired).IsRequired();
        builder.Property(request => request.AdditionalInformation).IsRequired().HasMaxLength(30);
        builder.Property(request => request.IsActive).IsRequired();
        builder.Property(request => request.CreatedAt).IsRequired();
        builder.Property(request => request.UpdatedAt).IsRequired();

        builder.HasIndex(request => request.BuildingId);
        builder.HasIndex(request => request.RequestedBy);
        builder.HasIndex(request => request.BudgetId);
        builder.HasIndex(request => new { request.IsActive, request.RequestedStartDate });

        builder.HasOne(request => request.Building)
            .WithMany()
            .HasForeignKey(request => request.BuildingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(request => request.RequestedByUser)
            .WithMany()
            .HasForeignKey(request => request.RequestedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(request => request.Budget)
            .WithMany()
            .HasForeignKey(request => request.BudgetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
