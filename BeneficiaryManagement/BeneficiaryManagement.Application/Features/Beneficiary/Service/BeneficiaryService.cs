using BeneficiaryManagement.Application.DTOs;
using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Application.Requests;
using BeneficiaryManagement.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BeneficiaryManagement.Application.Services;

public sealed class BeneficiaryService : IBeneficiaryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateBeneficiaryRequest> _createValidator;
    private readonly IValidator<UpdateBeneficiaryRequest> _updateValidator;
    private readonly ILogger<BeneficiaryService> _logger;

    public BeneficiaryService(
        IUnitOfWork unitOfWork,
        IValidator<CreateBeneficiaryRequest> createValidator,
        IValidator<UpdateBeneficiaryRequest> updateValidator,
        ILogger<BeneficiaryService> logger
    )
    {
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<BaseResponse<BeneficiaryDto>> CreateAsync(CreateBeneficiaryRequest request)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var beneficiary = new Beneficiary
            {
                Name = request.Name.Trim(),
                NationalId = request.NationalId.Trim(),
                DateOfBirth = request.DateOfBirth,
                FamilyMembers = request
                    .FamilyMembers.Select(fm => new FamilyMember
                    {
                        Name = fm.Name.Trim(),
                        Relation = fm.Relation,
                        Age = fm.Age
                    })
                    .ToList()
            };

            await _unitOfWork.Beneficiaries.AddAsync(beneficiary);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Beneficiary '{Name}' created successfully.", beneficiary.Name);

            return new BaseResponse<BeneficiaryDto>
            {
                Data = MapToResponseDto(beneficiary),
                Message = "Beneficiary created successfully."
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Failed to create beneficiary.");
            return new BaseResponse<BeneficiaryDto>
            {
                IsSuccess = false,
                Message = "Failed to create beneficiary."
            };
        }
    }

    public async Task<BaseResponse<BeneficiaryDto>> UpdateAsync(
        int id,
        UpdateBeneficiaryRequest request
    )
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var beneficiary = await _unitOfWork.Beneficiaries.GetByIdAsync(id);
            beneficiary.Name = request.Name.Trim();
            beneficiary.NationalId = request.NationalId.Trim();
            beneficiary.DateOfBirth = request.DateOfBirth;

            var requestMemberIds = request
                .FamilyMembers.Where(f => f.Id.HasValue && f.Id.Value != 0)
                .Select(f => f.Id.Value)
                .ToList();
                
            var toRemove = beneficiary
                .FamilyMembers.Where(f => !requestMemberIds.Contains(f.Id))
                .ToList();

            foreach (var rm in toRemove)
            {
                rm.IsDeleted = true;
                rm.DeletedAt = DateTime.UtcNow;
            }

            foreach (var fmRequest in request.FamilyMembers)
            {
                if (fmRequest.Id.HasValue && fmRequest.Id.Value != 0)
                {
                    var existingFm = beneficiary.FamilyMembers.FirstOrDefault(f =>
                        f.Id == fmRequest.Id.Value
                    );
                    if (existingFm != null)
                    {
                        existingFm.Name = fmRequest.Name.Trim();
                        existingFm.Relation = fmRequest.Relation;
                        existingFm.Age = fmRequest.Age;
                    }
                }
                else
                {
                    beneficiary.FamilyMembers.Add(
                        new FamilyMember
                        {
                            Name = fmRequest.Name.Trim(),
                            Relation = fmRequest.Relation,
                            Age = fmRequest.Age
                        }
                    );
                }
            }

            await _unitOfWork.Beneficiaries.UpdateAsync(beneficiary);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Beneficiary '{Id}' updated successfully.", beneficiary.Id);
            return new BaseResponse<BeneficiaryDto>
            {
                Data = MapToResponseDto(beneficiary),
                Message = "Beneficiary updated successfully."
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Failed to update beneficiary.");
            return new BaseResponse<BeneficiaryDto>
            {
                IsSuccess = false,
                Message = "Failed to update beneficiary."
            };
        }
    }

    public async Task<BaseResponse<BeneficiaryDto>> DeleteAsync(int id)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var beneficiary = await _unitOfWork.Beneficiaries.GetByIdAsync(id);
            if (beneficiary == null)
            {
                return new BaseResponse<BeneficiaryDto>
                {
                    IsSuccess = false,
                    Message = "Beneficiary not found."
                };
            }

            await _unitOfWork.Beneficiaries.DeleteAsync(beneficiary);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Beneficiary '{Id}' soft-deleted successfully.", beneficiary.Id);
            return new BaseResponse<BeneficiaryDto>
            {
                Message = "Beneficiary deleted successfully."
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Failed to delete beneficiary.");
            return new BaseResponse<BeneficiaryDto>
            {
                IsSuccess = false,
                Message = "Failed to delete beneficiary."
            };
        }
    }

    public async Task<BaseResponse<PaginatedResponse<BeneficiaryDto>>> GetAllAsync(
        GetAllBeneficiariesRequest request
    )
    {
        try
        {
            var (items, totalCount) = await _unitOfWork.Beneficiaries.GetPaginatedAsync(
                request.PageNumber,
                request.PageSize
            );
            return new BaseResponse<PaginatedResponse<BeneficiaryDto>>
            {
                Data = new PaginatedResponse<BeneficiaryDto>
                {
                    Data = items.Select(MapToResponseDto).ToList(),
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = totalCount
                },
                Message = "Success"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get beneficiaries.");
            return new BaseResponse<PaginatedResponse<BeneficiaryDto>>
            {
                IsSuccess = false,
                Message = "Failed to get beneficiaries."
            };
        }
    }

    public async Task<BaseResponse<BeneficiaryDto>> GetByIdAsync(int id)
    {
        try
        {
            var beneficiary = await _unitOfWork.Beneficiaries.GetByIdAsync(id);
            if (beneficiary is null)
            {
                return new BaseResponse<BeneficiaryDto>
                {
                    IsSuccess = false,
                    Message = "Beneficiary not found."
                };
            }
            return new BaseResponse<BeneficiaryDto>
            {
                Data = MapToResponseDto(beneficiary),
                IsSuccess = true,
                Message = "Success"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get beneficiary.");
            return new BaseResponse<BeneficiaryDto>
            {
                IsSuccess = false,
                Message = "Failed to get beneficiary."
            };
        }
    }

    private static BeneficiaryDto MapToResponseDto(Beneficiary beneficiary) =>
        new()
        {
            Id = beneficiary.Id,
            Name = beneficiary.Name,
            NationalId = beneficiary.NationalId,
            DateOfBirth = beneficiary.DateOfBirth,
            CreatedAt = beneficiary.CreatedAt,
            FamilyMembers = beneficiary
                .FamilyMembers
                .Where(fm => !fm.IsDeleted)
                .Select(fm => new FamilyMemberDto
                {
                    Id = fm.Id,
                    Name = fm.Name,
                    Relation = fm.Relation.ToString(),
                    Age = fm.Age
                })
                .ToList()
        };
}
