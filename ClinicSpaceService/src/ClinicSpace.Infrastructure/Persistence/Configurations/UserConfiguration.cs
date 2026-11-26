using ClinicSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .HasMaxLength(36)
            .HasDefaultValueSql("('MP' || nextval('\"UserIdSequence\"')::text)")
            .ValueGeneratedOnAdd();
        builder.Property(user => user.FirstName).IsRequired().HasMaxLength(30);
        builder.Property(user => user.LastName).IsRequired().HasMaxLength(30);
        builder.Property(user => user.EmailId).IsRequired().HasMaxLength(100);
        builder.Property(user => user.Role).IsRequired();
        builder.Property(user => user.Status).IsRequired();
        builder.Property(user => user.Password).IsRequired().HasMaxLength(100);
        builder.Property(user => user.CreatedAt).IsRequired();
        builder.Property(user => user.UpdatedAt).IsRequired();

        builder.HasIndex(user => user.EmailId).IsUnique();
    }
}
