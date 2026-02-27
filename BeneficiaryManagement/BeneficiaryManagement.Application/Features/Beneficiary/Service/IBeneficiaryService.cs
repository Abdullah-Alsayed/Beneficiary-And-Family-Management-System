using BeneficiaryManagement.Application.DTOs;
using BeneficiaryManagement.Application.Requests;

namespace BeneficiaryManagement.Application.Interfaces;

public interface IBeneficiaryService
{
    Task<BaseResponse<BeneficiaryDto>> CreateAsync(CreateBeneficiaryRequest dto);
    Task<BaseResponse<PaginatedResponse<BeneficiaryDto>>> GetAllAsync(GetAllBeneficiariesRequest request);
    Task<BaseResponse<BeneficiaryDto>> GetByIdAsync(int id);
    Task<BaseResponse<BeneficiaryDto>> UpdateAsync(int id, UpdateBeneficiaryRequest dto);
    Task<BaseResponse<BeneficiaryDto>> DeleteAsync(int id);
}
