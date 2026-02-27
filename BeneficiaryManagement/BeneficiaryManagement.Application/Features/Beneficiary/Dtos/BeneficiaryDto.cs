namespace BeneficiaryManagement.Application.DTOs;

public sealed class BeneficiaryDto:BaseEntityDto
{
    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public List<FamilyMemberDto> FamilyMembers { get; set; } = new();
}

