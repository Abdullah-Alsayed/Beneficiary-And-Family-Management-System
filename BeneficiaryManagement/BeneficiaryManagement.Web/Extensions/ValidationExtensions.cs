using Microsoft.AspNetCore.Mvc.ModelBinding;
using FluentValidation;

namespace BeneficiaryManagement.Web.Extensions;

public static class ValidationExtensions
{
    public static object GetErrors(this ModelStateDictionary modelState)
    {
        var errors = modelState
                .Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

        return new { IsSuccess = false, Message = string.Join(",", errors) };
    }
}
