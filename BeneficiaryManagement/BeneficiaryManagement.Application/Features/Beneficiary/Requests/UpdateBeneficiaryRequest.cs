namespace BeneficiaryManagement.Application.Requests;

public class UpdateBeneficiaryRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public List<UpdateFamilyMemberRequest> FamilyMembers { get; set; } = new();
}
