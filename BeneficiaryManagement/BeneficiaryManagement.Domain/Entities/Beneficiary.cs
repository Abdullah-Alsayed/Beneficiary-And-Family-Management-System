using BeneficiaryManagement.Domain.Common;

namespace BeneficiaryManagement.Domain.Entities;

public class Beneficiary : BaseEntity
{
    public Beneficiary() => FamilyMembers = new HashSet<FamilyMember>();

    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    public ICollection<FamilyMember> FamilyMembers { get; set; }
}
