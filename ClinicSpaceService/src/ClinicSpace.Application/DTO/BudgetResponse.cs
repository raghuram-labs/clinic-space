using ClinicSpace.Domain.Entities;

namespace ClinicSpace.Application.DTO;
public class BudgetResponse:Budget{
    public string StatusDescription { get; set; }
}