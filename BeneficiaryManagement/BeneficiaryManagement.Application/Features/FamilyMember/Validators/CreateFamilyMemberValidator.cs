using BeneficiaryManagement.Application.Requests;
using FluentValidation;

namespace BeneficiaryManagement.Application.Validators;

public sealed class CreateFamilyMemberValidator : AbstractValidator<CreateFamilyMemberRequest>
{
    public CreateFamilyMemberValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Family member name is required.")
            .MaximumLength(150)
            .WithMessage("Family member name must not exceed 150 characters.");

        RuleFor(x => x.Relation).IsInEnum().WithMessage("Select a valid family relation.");

        RuleFor(x => x.Age)
            .GreaterThan(0)
            .WithMessage("Age must be greater than 0.")
            .LessThanOrEqualTo(150)
            .WithMessage("Age must be a realistic value (≤ 150).");
    }
}
