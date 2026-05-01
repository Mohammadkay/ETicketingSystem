using ETicketingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETicketingSystem.Repository.Implementation.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable(
            "Tickets",
            table =>
            {
                table.HasCheckConstraint("CK_Tickets_Price_Positive", "\"Price\" > 0");
                table.HasCheckConstraint("CK_Tickets_QuotaTotal_Positive", "\"QuotaTotal\" > 0");
                table.HasCheckConstraint("CK_Tickets_QuotaRemaining_NonNegative", "\"QuotaRemaining\" >= 0");
                table.HasCheckConstraint("CK_Tickets_QuotaRemaining_MaxTotal", "\"QuotaRemaining\" <= \"QuotaTotal\"");
            });

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.Xmin).IsRowVersion();
    }
}
