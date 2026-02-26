using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TicketBooking.Domain.Booking.Entity;
using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Infrastructure.Booking.Configuration
{
    public class LoyaltyPointConfiguration : IEntityTypeConfiguration<LoyaltyPoint>
    {
        public void Configure(EntityTypeBuilder<LoyaltyPoint> builder)
        {
            // map to existing table in the database dbo.LoyaltyPoints
            builder.ToTable("LoyaltyPoints");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedOn");

            builder.Property(x => x.ModifiedAt)
                .HasColumnName("ModifiedOn");
        }
    }
}
