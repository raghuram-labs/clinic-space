using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Exceptions;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Domain.Enums;
using ClinicSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Repositories;
public class BudgetRepository : IBudgetRepository
{
    private readonly ClinicSpaceDbContext _dbContext;

    public BudgetRepository(ClinicSpaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BudgetResponse> AddAsync(BudgetRequest request, CancellationToken cancellationToken)
    {
        var budget = new Domain.Entities.Budget
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailId = request.EmailId,
            CostCode = request.CostCode,
            // Status = request.Status
        };

        await _dbContext.Budgets.AddAsync(budget, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        var budgetResponse = new BudgetResponse
        {
            Id = budget.Id,
            FirstName = budget.FirstName,
            LastName = budget.LastName,
            EmailId = budget.EmailId,
            CostCode = budget.CostCode,
            Status = budget.Status,
            StatusDescription = Enum.GetName(typeof(UserStatus), budget.Status) ?? throw new InvalidOperationException($"Unknown budget status value: {budget.Status}"),
        };
        return budgetResponse;
    }

    public async Task<BudgetResponse> GetByIdAsync(int budgetId, CancellationToken cancellationToken)
    {
        var budget = await _dbContext.Budgets.FindAsync(budgetId, cancellationToken) ?? throw new ResourceNotFoundException("Budget not found.");
        
        return new BudgetResponse
        {
            Id = budget.Id,
            FirstName = budget.FirstName,
            LastName = budget.LastName,
            EmailId = budget.EmailId,
            CostCode = budget.CostCode,
            Status = budget.Status,
            StatusDescription = Enum.GetName(typeof(UserStatus), budget.Status) ?? throw new InvalidOperationException($"Unknown budget status value: {budget.Status}"),
        };
    }

    public async Task<List<BudgetResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var budgets = await _dbContext.Budgets.ToListAsync(cancellationToken);
        var budgetResponses = budgets.Select(b => new BudgetResponse
        {
            Id = b.Id,
            FirstName = b.FirstName,
            LastName = b.LastName,
            EmailId = b.EmailId,
            CostCode = b.CostCode,
            Status = b.Status,
            StatusDescription = Enum.GetName(typeof(UserStatus), b.Status) ?? throw new InvalidOperationException($"Unknown budget status value: {b.Status}"),
        }).ToList();
        
        return budgetResponses;
    }

    public async Task<BudgetResponse> GetByCostCodeAsync(int costCode, CancellationToken cancellationToken)
    {
        var budget = await _dbContext.Budgets.FirstOrDefaultAsync(b => (int)b.CostCode == (int)costCode, cancellationToken) ?? throw new ResourceNotFoundException("Budget not found.");
        
        return new BudgetResponse
        {
            Id = budget.Id,
            FirstName = budget.FirstName,
            LastName = budget.LastName,
            EmailId = budget.EmailId,
            CostCode = budget.CostCode,
            Status = budget.Status,
            StatusDescription = Enum.GetName(typeof(UserStatus), budget.Status) ?? throw new InvalidOperationException($"Unknown budget status value: {budget.Status}"),
        };
    }
}