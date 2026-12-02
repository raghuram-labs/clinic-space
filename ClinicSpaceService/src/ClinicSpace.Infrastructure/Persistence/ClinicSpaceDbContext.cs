using ClinicSpace.Domain.Entities;
using ClinicSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Persistence;

public sealed class ClinicSpaceDbContext(DbContextOptions<ClinicSpaceDbContext> options) : DbContext(options)
{
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<ClinicalSpaceRequest> ClinicalSpaceRequests => Set<ClinicalSpaceRequest>();
    public DbSet<ClinicalSpaceStatus> ClinicalSpaceStatuses => Set<ClinicalSpaceStatus>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("BudgetIdSequence").StartsAt(1000);
        modelBuilder.HasSequence<long>("UserIdSequence").StartsAt(1000);
        modelBuilder.HasSequence<long>("ClinicalSpaceRequestIdSequence").StartsAt(1000);
        modelBuilder.HasSequence<long>("ClinicalSpaceStatusIdSequence")
            .StartsAt(1000)
            .HasMax(9_999_999);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClinicSpaceDbContext).Assembly);

        var seededAt = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<User>().HasData(
            new User { Id = "MP1000", FirstName = "Pat", LastName = "Jones", EmailId = "pat.jones@example.nhs.uk", Role = UserRole.Admin, Status = UserStatus.Active, Password = "AdminPass123", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1001", FirstName = "Aman", LastName = "Singh", EmailId = "aman.singh@example.nhs.uk", Role = UserRole.Admin, Status = UserStatus.Active, Password = "AdminPass123", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1002", FirstName = "Jordan", LastName = "Brown", EmailId = "jordan.brown@example.nhs.uk", Role = UserRole.Admin, Status = UserStatus.Active, Password = "AdminPass123", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1003", FirstName = "Riley", LastName = "Green", EmailId = "riley.green@example.nhs.uk", Role = UserRole.Admin, Status = UserStatus.Active, Password = "AdminPass123", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1004", FirstName = "Alex", LastName = "Evans", EmailId = "alex.evans@example.nhs.uk", Role = UserRole.Staff, Status = UserStatus.Active, Password = "Password123!", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1005", FirstName = "Morgan", LastName = "Wood", EmailId = "morgan.wood@example.nhs.uk", Role = UserRole.Staff, Status = UserStatus.Active, Password = "Password123!", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1006", FirstName = "Sara", LastName = "Khan", EmailId = "sara.khan@example.nhs.uk", Role = UserRole.Staff, Status = UserStatus.Active, Password = "Password123!", CreatedAt = seededAt, UpdatedAt = seededAt },
            new User { Id = "MP1007", FirstName = "Jamie", LastName = "Clarke", EmailId = "jamie.clarke@example.nhs.uk", Role = UserRole.Staff, Status = UserStatus.Active, Password = "Password123!", CreatedAt = seededAt, UpdatedAt = seededAt }
        );
    }
}
