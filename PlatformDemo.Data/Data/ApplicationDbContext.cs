using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data.Models;

namespace PlatformDemo.Data.Data
{
    /// <summary>
    /// Entity Framework DbContext for the Platform Demo application
    /// Manages ServicePlans and Timesheets entities
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Constructor accepting DbContext options
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet for ServicePlan entities
        /// </summary>
        public DbSet<ServicePlan> ServicePlans { get; set; } = null!;

        /// <summary>
        /// DbSet for Timesheet entities
        /// </summary>
        public DbSet<Timesheet> Timesheets { get; set; } = null!;
        
        // Define static IDs for seeding to maintain relationships
        private static readonly Guid TechStartupPlanId = Guid.NewGuid();
        private static readonly Guid RetailSolutionsPlanId = Guid.NewGuid();

        /// <summary>
        /// Configure entity relationships and seed sample data
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);

            // Configure ServicePlan entity
            modelBuilder.Entity<ServicePlan>(entity =>
            {
                entity.HasKey(e => e.ServicePlanId);
        
                // DDD: Map the navigation to the private backing field
                var navigation = entity.Metadata.FindNavigation(nameof(ServicePlan.Timesheets));
                navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);

                entity.HasMany(e => e.Timesheets)
                    .WithOne(e => e.ServicePlan)
                    .HasForeignKey(e => e.ServicePlanId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Timesheet entity
            modelBuilder.Entity<Timesheet>(entity =>
            {
                entity.HasKey(e => e.TimesheetId);
        
                // Ensure the FK is explicitly mapped since it's a Guid now
                entity.Property(e => e.ServicePlanId).IsRequired();
            });

            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seed Service Plans and Timesheets
        /// </summary>
        /// <param name="modelBuilder"></param>
        private static void SeedData(ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var plans = new List<ServicePlan>();
            var timesheets = new List<Timesheet>();

            // Create 12 Service Plans
            for (var i = 1; i <= 12; i++)
            {
                var planId = Guid.Parse($"00000000-0000-0000-0000-{i:D12}");
                var planName = i switch {
                    1 => "Tech Startup Basic",
                    2 => "Retail Solutions Standard",
                    3 => "Healthcare Premium",
                    4 => "Financial Enterprise",
                    _ => $"Service Plan {i}"
                };

                plans.Add(new ServicePlan(planId, planName, "Standard", seedDate.AddMonths(-i)));

                // Create varied number of timesheets (0 to 4)
                // Plan 6 will have 0 to satisfy the "even if it has no timesheets" requirement
                var timesheetCount = (i == 6) ? 0 : (i % 5); 

                for (var j = 1; j <= timesheetCount; j++)
                {
                    var tsId = Guid.Parse($"{i:D8}-0000-0000-0000-{j:D12}");
                    timesheets.Add(new Timesheet(
                        tsId, 
                        planId, 
                        seedDate.AddDays(-j).AddHours(9), 
                        seedDate.AddDays(-j).AddHours(14), 
                        $"Maintenance Work {j} for {planName}"
                    ));
                }
            }

            modelBuilder.Entity<ServicePlan>().HasData(plans);
            modelBuilder.Entity<Timesheet>().HasData(timesheets);
        }
    }
}
