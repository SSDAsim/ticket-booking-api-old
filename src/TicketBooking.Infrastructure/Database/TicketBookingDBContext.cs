using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Common;
using TicketBooking.Domain.Entities;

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
            .Where(e => e.Entity is AuditableEntity &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (AuditableEntity)entry.Entity;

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
    #region Overrides
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("identity");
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
