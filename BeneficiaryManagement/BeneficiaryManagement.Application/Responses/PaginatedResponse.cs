namespace BeneficiaryManagement.Application.DTOs;
public sealed class PaginatedResponse<T> : BaseResponse
{
    public List<T> Data { get; set; } = new();
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; } = 0;
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}
