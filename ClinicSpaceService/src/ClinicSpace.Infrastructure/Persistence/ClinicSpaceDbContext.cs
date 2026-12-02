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
        modelBuilder.Entity<Budget>().HasData(
            new Budget { Id = 1000, FirstName = "Lee", LastName = "Wilson", EmailId = "lee.wilson@example.nhs.uk", CostCode = 1010, Status = UserStatus.Active, CreatedAt = seededAt, UpdatedAt = seededAt },
            new Budget { Id = 1001, FirstName = "Casey", LastName = "Hughes", EmailId = "casey.hughes@example.nhs.uk", CostCode = 1020, Status = UserStatus.Active, CreatedAt = seededAt, UpdatedAt = seededAt },
            new Budget { Id = 1002, FirstName = "Taylor", LastName = "Patel", EmailId = "taylor.patel@example.nhs.uk", CostCode = 1030, Status = UserStatus.Active, CreatedAt = seededAt, UpdatedAt = seededAt },
            new Budget { Id = 1003, FirstName = "Drew", LastName = "Cooper", EmailId = "drew.cooper@example.nhs.uk", CostCode = 1040, Status = UserStatus.Active, CreatedAt = seededAt, UpdatedAt = seededAt }
        );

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

        var regionNames = new[]
        {
            "Staffordshire",
            "Shropshire",
            "West Midlands",
            "Worcestershire",
            "Warwickshire",
            "Derbyshire",
            "Nottinghamshire",
            "Leicestershire",
            "Northamptonshire",
            "Lincolnshire",
            "Herefordshire"
        };
        modelBuilder.Entity<Region>().HasData(
            regionNames.Select((name, index) => new Region { Id = index + 1, Name = name }));

        var sites = new (int RegionId, string Name)[]
        {
            (1, "Stafford Community Health Hub"),
            (1, "Cannock Wellbeing Campus"),
            (2, "Shrewsbury Integrated Care Centre"),
            (2, "Oswestry Community Clinic"),
            (3, "Birmingham South Health Centre"),
            (3, "Dudley Community Hospital Site"),
            (4, "Worcester Riverside Clinic"),
            (4, "Redditch Health & Wellbeing Centre"),
            (5, "Nuneaton Wellbeing Hub"),
            (5, "Leamington Spa Community Clinic"),
            (6, "Derby City Health Hub"),
            (6, "Chesterfield Community Clinic"),
            (7, "Nottingham North Community Centre"),
            (7, "Mansfield Health Hub"),
            (8, "Leicester Central Clinic"),
            (8, "Loughborough Health Campus"),
            (9, "Northampton East Clinic"),
            (9, "Kettering Community Health Hub"),
            (10, "Lincoln City Clinic"),
            (10, "Boston Community Health Centre"),
            (11, "Hereford Community Clinic"),
            (11, "Ross-on-Wye Health Hub")
        };
        modelBuilder.Entity<Site>().HasData(
            sites.Select((site, index) => new Site
            {
                Id = index + 1,
                RegionId = site.RegionId,
                Name = site.Name
            }));

        var buildings = new (int SiteId, string Name)[]
        {
            (1, "Alder House"),
            (1, "Birch House"),
            (2, "Cedar House"),
            (2, "Hawthorn House"),
            (3, "Rowan House"),
            (3, "Willow House"),
            (4, "Sycamore House"),
            (4, "Beech House"),
            (5, "Chestnut House"),
            (5, "Linden House"),
            (6, "Maple House"),
            (6, "Oak House"),
            (7, "Ash House"),
            (7, "Elm House"),
            (8, "Juniper House"),
            (8, "Yew House"),
            (9, "Hazel House"),
            (9, "Ivy House"),
            (10, "Heather House"),
            (10, "Bracken House"),
            (11, "Fern House"),
            (11, "Meadow House"),
            (12, "Brook House"),
            (12, "Riverside House"),
            (13, "Hilltop House"),
            (13, "Parkview House"),
            (14, "Orchard House"),
            (14, "Rosewood House"),
            (15, "Stonebridge House"),
            (15, "Kingsgate House"),
            (16, "Queensgate House"),
            (16, "Regent House"),
            (17, "Victoria House"),
            (17, "Churchill House"),
            (18, "Cavendish House"),
            (18, "Lichfield House"),
            (19, "Tamworth House"),
            (19, "Trent House"),
            (20, "Severn House"),
            (20, "Avon House"),
            (21, "Meridian House"),
            (21, "Northgate House"),
            (22, "Southgate House"),
            (22, "Westfield House")
        };
        modelBuilder.Entity<Building>().HasData(
            buildings.Select((building, index) => new Building
            {
                Id = index + 1,
                SiteId = building.SiteId,
                Name = building.Name
            }));
    }
}
