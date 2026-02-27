namespace BeneficiaryManagement.Application.Requests;

public sealed class CreateBeneficiaryRequest
{
    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public List<CreateFamilyMemberRequest> FamilyMembers { get; set; } = new();
}
