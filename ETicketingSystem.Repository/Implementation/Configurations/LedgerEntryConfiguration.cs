using ETicketingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETicketingSystem.Repository.Implementation.Configurations;

public class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.ToTable(
            "LedgerEntries",
            table => { table.HasCheckConstraint("CK_LedgerEntries_Amount_Positive", "\"Amount\" > 0"); });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EntryType).HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(x => x.AccountCode).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.EntryTimestamp).IsRequired();

        builder.HasOne(x => x.Transaction)
            .WithMany(x => x.LedgerEntries)
            .HasForeignKey(x => x.TransactionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
