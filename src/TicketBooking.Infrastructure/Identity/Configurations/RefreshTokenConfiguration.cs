using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Infrastructure.Identity.Configurations
{

    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens", "identity");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();
        }
    }
}
