using BeneficiaryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeneficiaryManagement.Infrastructure.Configurations;
public sealed class FamilyMemberConfiguration : IEntityTypeConfiguration<FamilyMember>
{
    public void Configure(EntityTypeBuilder<FamilyMember> builder)
    {
        builder.ToTable("FamilyMembers");

        builder.Property(fm => fm.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(fm => fm.Relation)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(fm => fm.Age)
            .IsRequired();

        builder.Property(fm => fm.BeneficiaryId)
            .IsRequired();

        builder.Property(fm => fm.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
