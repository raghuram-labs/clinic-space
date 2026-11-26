using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class ClinicalSpaceStatusConfiguration : IEntityTypeConfiguration<ClinicalSpaceStatus>
{
    public void Configure(EntityTypeBuilder<ClinicalSpaceStatus> builder)
    {
        builder.ToTable("clinical_space_statuses");
        builder.HasKey(status => status.Id);

        builder.Property(status => status.Id)
            .HasMaxLength(10)
            .HasDefaultValueSql("('CSS' || nextval('\"ClinicalSpaceStatusIdSequence\"')::text)")
            .ValueGeneratedOnAdd();
        builder.Property(status => status.ClinicalSpaceRequestId).IsRequired();
        builder.Property(status => status.Status).IsRequired();
        builder.Property(status => status.ActionTakenBy).IsRequired();
        builder.Property(status => status.StatusNote).HasMaxLength(500);
        builder.Property(status => status.CreatedAt).IsRequired();
        builder.Property(status => status.UpdatedAt).IsRequired();

        builder.HasIndex(status => status.ClinicalSpaceRequestId);
        builder.HasIndex(status => status.ActionTakenBy);

        builder.HasOne(status => status.ClinicalSpaceRequest)
            .WithMany()
            .HasForeignKey(status => status.ClinicalSpaceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(status => status.ActionTakenByUser)
            .WithMany()
            .HasForeignKey(status => status.ActionTakenBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
