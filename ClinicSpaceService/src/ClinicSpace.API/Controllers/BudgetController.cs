using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;
[ApiController]
[Authorize]
[Route("api/v1/budget")]
public class BudgetController(IBudgetService budgetService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BudgetResponse>> CreateBudget(
        [FromBody] BudgetRequest request,
        CancellationToken cancellationToken)
    {
        var response = await budgetService.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateBudget), response);
    }

    [HttpGet("{budgetId:int}")]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BudgetResponse>> GetBudgetById(
        [FromRoute] int budgetId,
        CancellationToken cancellationToken)
    {
        var response = await budgetService.GetByIdAsync(budgetId, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType<List<BudgetResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<BudgetResponse>>> GetAllBudgets(
        CancellationToken cancellationToken)
    {
        var response = await budgetService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("cost/{costCode}")]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BudgetResponse>> GetBudgetByCostCode(
        [FromRoute] int costCode,
        CancellationToken cancellationToken)
    {
        var response = await budgetService.GetByCostCodeAsync(costCode, cancellationToken);
        return Ok(response);
    }
}
