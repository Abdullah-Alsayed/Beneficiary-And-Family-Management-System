using BeneficiaryManagement.Domain.Common;
using BeneficiaryManagement.Domain.Enums;

namespace BeneficiaryManagement.Domain.Entities;

public class FamilyMember : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Relationship Relation { get; set; }
    public int Age { get; set; }
    public int BeneficiaryId { get; set; }
    
    public Beneficiary Beneficiary { get; set; } = null!;
}
