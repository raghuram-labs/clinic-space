using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("budgets", table =>
            table.HasCheckConstraint(
                "CK_budgets_CostCode_Range",
                "\"CostCode\" BETWEEN 1000 AND 999999"));
        builder.HasKey(budget => budget.Id);

        builder.Property(budget => budget.Id)
            .HasDefaultValueSql("nextval('\"BudgetIdSequence\"')")
            .ValueGeneratedOnAdd();
        builder.Property(budget => budget.FirstName).IsRequired().HasMaxLength(30);
        builder.Property(budget => budget.LastName).IsRequired().HasMaxLength(30);
        builder.Property(budget => budget.EmailId).IsRequired().HasMaxLength(100);
        builder.Property(budget => budget.CostCode).IsRequired();
        builder.Property(budget => budget.Status).IsRequired();
        builder.Property(budget => budget.CreatedAt).IsRequired();
        builder.Property(budget => budget.UpdatedAt).IsRequired();

        builder.HasIndex(budget => budget.EmailId).IsUnique();
    }
}
