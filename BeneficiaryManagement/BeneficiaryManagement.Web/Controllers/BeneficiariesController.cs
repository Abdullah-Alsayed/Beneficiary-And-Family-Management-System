using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Application.Requests;
using BeneficiaryManagement.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BeneficiaryManagement.Web.Controllers;


public sealed class BeneficiariesController : Controller
{
    private readonly IBeneficiaryService _beneficiaryService;
    private readonly ILogger<BeneficiariesController> _logger;

    public BeneficiariesController(
        IBeneficiaryService beneficiaryService,
        ILogger<BeneficiariesController> logger)
    {
        _beneficiaryService = beneficiaryService;
        _logger = logger;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> List([FromQuery] GetAllBeneficiariesRequest request)
    {
        var response = await _beneficiaryService.GetAllAsync(request);
        return Ok(response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBeneficiaryRequest model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrors());
        try
        {
            var response = await _beneficiaryService.CreateAsync(model);
            if (!response.IsSuccess)
                return BadRequest(response);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during beneficiary creation.");
            return StatusCode(500, new { success = false, message = "An unexpected error occurred. Please try again." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var response = await _beneficiaryService.GetByIdAsync(id);
            if (!response.IsSuccess)
                return BadRequest(response);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving details.");
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateBeneficiaryRequest model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrors());
        try
        {
            var response = await _beneficiaryService.UpdateAsync(model.Id, model);
            if (!response.IsSuccess)
                return BadRequest(response);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during beneficiary update.");
            return StatusCode(500, new { success = false, message = "An unexpected error occurred." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var response = await _beneficiaryService.DeleteAsync(id);
            if (!response.IsSuccess)
                return BadRequest(response);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during beneficiary deletion.");
            return StatusCode(500, new { success = false, message = "An unexpected error occurred." });
        }
    }
}
