namespace BeneficiaryManagement.Application.DTOs;

public class BaseResponse
{
    public bool IsSuccess { get; set; } = true;
    public string Message { get; set; } = string.Empty;
}

public class BaseResponse<T> : BaseResponse
{
    public T Data { get; set; } = default!;
}


