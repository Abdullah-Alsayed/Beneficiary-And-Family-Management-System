using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Application.Requests;
using FluentValidation;

namespace BeneficiaryManagement.Application.Validators;

public sealed class CreateBeneficiaryValidator : AbstractValidator<CreateBeneficiaryRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateBeneficiaryValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Beneficiary name is required.")
            .MaximumLength(150)
            .WithMessage("Name must not exceed 150 characters.");

        RuleFor(x => x.NationalId)
            .NotEmpty()
            .WithMessage("National ID is required.")
            .Length(14)
            .WithMessage("National ID must be exactly 14 digits.")
            .Matches(@"^[0-9]{14}$")
            .WithMessage("National ID must contain only numbers.");

        RuleFor(x => x.NationalId)
            .Must(nid => !_unitOfWork.Beneficiaries.ExistsAsync(nid).GetAwaiter().GetResult())
            .WithMessage("A beneficiary with this National ID already exists.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date of birth is required.")
            .LessThan(DateTime.Today)
            .WithMessage("Date of birth must be in the past.")
            .GreaterThan(DateTime.Today.AddYears(-120))
            .WithMessage("Please enter a valid date of birth.");

        RuleFor(x => x.FamilyMembers)
            .NotEmpty()
            .WithMessage("At least one family member is required.")
            .Must(list => list != null && list.Count > 0)
            .WithMessage("You must add at least one family member before saving.")
            .Must(list =>
            {
                if (list == null)
                    return true;
                var names = list.Select(m => m.Name?.Trim().ToLower())
                    .Where(n => !string.IsNullOrEmpty(n));
                return names.Count() == names.Distinct().Count();
            })
            .WithMessage("Family members cannot have duplicate names.");

        RuleForEach(x => x.FamilyMembers).SetValidator(new CreateFamilyMemberValidator());
    }
}
