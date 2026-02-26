using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Booking.Entity;
using TicketBooking.Domain.Common;
using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Infrastructure.Database;

public class TicketBookingDbContext : DbContext
{
    public TicketBookingDbContext(DbContextOptions<TicketBookingDbContext> options)
        : base(options)
    {
    }

  
    private void ApplyAuditInformation()
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseEntity &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entity.ModifiedAt = DateTime.UtcNow;
            }
        }
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // map LoyaltyPoints to the table
    public DbSet<LoyaltyPoint> LoyaltyPoints => Set<LoyaltyPoint>();
    #region Overrides
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TicketBookingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    public override int SaveChanges()
    {
        ApplyAuditInformation();
        return base.SaveChanges();
    }

    #endregion

}
