using HotelFinder.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HotelFinder.DataAccess
{
    public class HotelDBContext:DbContext
    {

        private readonly IConfiguration _configuration;

        public HotelDBContext(DbContextOptions<HotelDBContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hotel>()
                .Property(x => x.CreateDateTime)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Hotel>()
                .Property(x => x.UpdateDateTime)
                .HasDefaultValueSql("GETDATE()");
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries<Hotel>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Modified)
                {
                    entityEntry.Entity.UpdateDateTime = DateTime.Now;
                }
                else if (entityEntry.State == EntityState.Added)
                {
                    entityEntry.Entity.CreateDateTime = DateTime.Now;
                    entityEntry.Entity.UpdateDateTime = DateTime.Now;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }


        public DbSet<Hotel> Hotels { get; set; }
    }
    
}
