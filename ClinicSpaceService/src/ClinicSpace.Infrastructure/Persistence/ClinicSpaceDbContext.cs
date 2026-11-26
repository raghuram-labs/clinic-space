using ClinicSpace.Domain.Entities;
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
    }
}
