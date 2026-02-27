using BeneficiaryManagement.Domain.Enums;

namespace BeneficiaryManagement.Application.Requests;

public class UpdateFamilyMemberRequest
{
    public int? Id { get; set; } 
    public string Name { get; set; } = string.Empty;
    public Relationship Relation { get; set; }
    public int Age { get; set; }
}

