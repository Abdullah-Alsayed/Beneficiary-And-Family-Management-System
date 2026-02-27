using BeneficiaryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeneficiaryManagement.Infrastructure.Configurations;

public sealed class BeneficiaryConfiguration : IEntityTypeConfiguration<Beneficiary>
{
    public void Configure(EntityTypeBuilder<Beneficiary> builder)
    {
        builder.ToTable("Beneficiaries");

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.NationalId)
            .IsRequired()
            .HasMaxLength(50);

        // ── Unique index on NationalId (enforced at DB level) ───────────────
        builder.HasIndex(b => b.NationalId)
            .IsUnique()
            .HasDatabaseName("IX_Beneficiaries_NationalId");

        builder.Property(b => b.DateOfBirth)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(b => b.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // ── One-to-Many: Beneficiary → FamilyMembers ─────────────────────
        builder.HasMany(b => b.FamilyMembers)
            .WithOne(fm => fm.Beneficiary)
            .HasForeignKey(fm => fm.BeneficiaryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
