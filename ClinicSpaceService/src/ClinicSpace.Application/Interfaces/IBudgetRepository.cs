using ClinicSpace.Application.DTO;

namespace ClinicSpace.Application.Interfaces;
public interface IBudgetRepository
{
    Task<BudgetResponse> AddAsync(
        BudgetRequest request,
        CancellationToken cancellationToken);
    
    Task<BudgetResponse> GetByIdAsync(
        Guid budgetId,
        CancellationToken cancellationToken);
    
    Task<List<BudgetResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<BudgetResponse> GetByCostCodeAsync(
        int costCode,
        CancellationToken cancellationToken);
    
}