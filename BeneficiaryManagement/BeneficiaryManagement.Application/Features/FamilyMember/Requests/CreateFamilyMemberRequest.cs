using BeneficiaryManagement.Domain.Enums;

namespace BeneficiaryManagement.Application.Requests;

public sealed class CreateFamilyMemberRequest
{
    public string Name { get; set; } = string.Empty;
    public Relationship Relation { get; set; }
    public int Age { get; set; }
}

