using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Application.Requests;
using FluentValidation;

namespace BeneficiaryManagement.Application.Validators;

public sealed class UpdateBeneficiaryValidator : AbstractValidator<UpdateBeneficiaryRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBeneficiaryValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Id).NotEmpty().WithMessage("Beneficiary ID is required.");

        RuleFor(x => x.Id)
            .Must(id => _unitOfWork.Beneficiaries.GetByIdAsync(id).GetAwaiter().GetResult() != null)
            .WithMessage("beneficiary Not exists.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Beneficiary name is required.")
            .MaximumLength(150)
            .WithMessage("Beneficiary name must not exceed 150 characters.");

        RuleFor(x => x.NationalId)
            .NotEmpty()
            .WithMessage("National ID is required.")
            .Length(14)
            .WithMessage("National ID must be exactly 14 digits.")
            .Matches(@"^[0-9]{14}$")
            .WithMessage("National ID must contain only numbers.");

        RuleFor(x => x.NationalId)
            .Must((model, nid) => !_unitOfWork.Beneficiaries.ExistsAsync(nid, model.Id).GetAwaiter().GetResult())
            .WithMessage("Another beneficiary with this National ID already exists.");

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
            .Must(members => members != null && members.Count > 0)
            .WithMessage("At least one family member must be added.")
            .Must(list =>
            {
                if (list == null)
                    return true;
                var names = list.Select(m => m.Name?.Trim().ToLower())
                    .Where(n => !string.IsNullOrEmpty(n));
                return names.Count() == names.Distinct().Count();
            })
            .WithMessage("Family members cannot have duplicate names.");

        RuleForEach(x => x.FamilyMembers).SetValidator(new UpdateFamilyMemberValidator());
    }
}
