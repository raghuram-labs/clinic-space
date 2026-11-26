using ClinicSpace.Application.DTO;

namespace ClinicSpace.Application.Interfaces;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    public BudgetService(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public Task<BudgetResponse> AddAsync(BudgetRequest request, CancellationToken cancellationToken)
    {
        var budgetResponse = _budgetRepository.AddAsync(request, cancellationToken);
        return budgetResponse;
    }

    public Task<List<BudgetResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var budgetResponses = _budgetRepository.GetAllAsync(cancellationToken);
        return budgetResponses;
    }

    public Task<BudgetResponse> GetByCostCodeAsync(int costCode, CancellationToken cancellationToken)
    {
        var budgetResponse = _budgetRepository.GetByCostCodeAsync(costCode, cancellationToken);
        return budgetResponse;
    }

    public Task<BudgetResponse> GetByIdAsync(Guid budgetId, CancellationToken cancellationToken)
    {
        var budgetResponse = _budgetRepository.GetByIdAsync(budgetId, cancellationToken);
        return budgetResponse;
    }
}